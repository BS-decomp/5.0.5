#!/usr/bin/env python3
"""Historical byte-level slicer for Unity 4.7 static-batch combined meshes.

This utility copies vertex positions in the combined mesh coordinate frame.
It does NOT apply each renderer's inverse world transform. Its output therefore
is not safe to use as final scene geometry while the original Transform is kept.
Use the Unity Editor tool
BSRecovery.StaticBatchGeometryRecovery505.RecoverAllHeadless for recovery.

The legacy --apply path is now guarded and requires --allow-raw-world-space.
That override is only for forensic regeneration of the original raw subsets.

For every renderer in a manifest:
  * the combined mesh asset named by meshGuid is sliced by m_SubsetIndices:
    vertices of every referenced submesh become one vertex buffer, indices are
    rebased to that buffer, one submesh per original subset, AABBs copied;
  * the slice is re-parsed and checked against the manifest (vertex count,
    position hash, UV2 hash, per-subset index hash) before anything is written;
  * the mesh is written as Assets/RecoveredGeometry/<token>/<Scene>/Renderer-<id>.asset
    plus a .meta with the deterministic GUID from the manifest;
  * the scene MeshFilter is pointed at it, m_SubsetIndices is cleared, and
    m_LightmapTilingOffset is set to identity.

Scenes and their .meta files are backed up outside git to
backups/<token>/<path> before the first edit.  One scene per run can be
reverted with --revert <levelN>.

Usage:
  build:  python3 tools/slice_static_batches.py --manifests tools/geometry --scene level1 --apply
  check:  python3 tools/slice_static_batches.py --manifests tools/geometry --scene level1
  revert: python3 tools/slice_static_batches.py --manifests tools/geometry --revert level1
"""

import argparse
import glob
import hashlib
import json
import os
import re
import shutil
import sys
import time

_COMPONENT_SIZE = {0: 4, 1: 2, 2: 4, 3: 4, 4: 4, 5: 4, 6: 2, 7: 1,
                   8: 4, 9: 4, 10: 8}

MESH_FILE_ID = 4300000
IDENTITY_TILING = "{x: 1, y: 1, z: 0, w: 0}"

DOC_RE = re.compile(r"\n--- !u!(\d+) &(\d+)\n")


def sha256(b):
    return hashlib.sha256(b).hexdigest()


def hex_field(text, name):
    m = re.search(r"\n\s*%s: ?([0-9a-fA-F]*)" % re.escape(name), text)
    if not m:
        raise ValueError("missing field %s" % name)
    return bytes.fromhex(m.group(1))


# --------------------------------------------------------------- mesh parse

def parse_mesh_asset(path):
    t = open(path, encoding="utf-8", newline="").read()
    vc = int(re.search(r"m_VertexCount: (\d+)", t).group(1))
    cur = int(re.search(r"m_CurrentChannels: (\d+)", t).group(1))
    chans = []
    blk = re.search(r"m_Channels:\n((?:    - .*\n(?:      .*\n)*)*)", t).group(1)
    for b in re.findall(r"- stream: (\d+)\n\s+offset: (\d+)\n\s+format: (\d+)\n"
                        r"\s+dimension: (\d+)", blk):
        chans.append({"stream": int(b[0]), "offset": int(b[1]),
                      "format": int(b[2]), "dimension": int(b[3])})
    streams = []
    blk = re.search(r"m_Streams:\n((?:    - .*\n(?:      .*\n)*)*)", t).group(1)
    for b in re.findall(r"- channelMask: (\d+)\n\s+offset: (\d+)\n\s+stride: (\d+)\n"
                        r"\s+dividerOp: (\d+)\n\s+frequency: (\d+)", blk):
        streams.append({"channelMask": int(b[0]), "offset": int(b[1]),
                        "stride": int(b[2]), "dividerOp": int(b[3]),
                        "frequency": int(b[4])})
    data = hex_field(t, "_typelessdata")
    ib = hex_field(t, "m_IndexBuffer")
    subs = []
    for b in re.findall(
            r"- serializedVersion: 2\n\s+firstByte: (\d+)\n\s+indexCount: (\d+)\n"
            r"\s+topology: (\d+)\n\s+firstVertex: (\d+)\n\s+vertexCount: (\d+)\n"
            r"\s+localAABB:\n\s+m_Center: \{([^}]*)\}\n\s+m_Extent: \{([^}]*)\}",
            t):
        subs.append({"firstByte": int(b[0]), "indexCount": int(b[1]),
                     "topology": int(b[2]), "firstVertex": int(b[3]),
                     "vertexCount": int(b[4]), "center": b[5], "extent": b[6]})
    return {"vertexCount": vc, "currentChannels": cur, "channels": chans,
            "streams": streams, "vertexData": data, "indexBuffer": ib,
            "subMeshes": subs}


def channel_bytes(mesh, ci, indices=None):
    ch = mesh["channels"][ci]
    stream = mesh["streams"][ch["stream"]]
    stride = stream["stride"]
    width = ch["dimension"] * _COMPONENT_SIZE[ch["format"]]
    base = stream["offset"] + ch["offset"]
    data = mesh["vertexData"]
    if indices is None:
        indices = range(mesh["vertexCount"])
    out = bytearray()
    for i in indices:
        off = base + i * stride
        if off + width > len(data):
            raise ValueError("channel %d out of range" % ci)
        out += data[off:off + width]
    return bytes(out)


def uv2_float_bytes(mesh, indices=None):
    ch = mesh["channels"][4]
    stream = mesh["streams"][ch["stream"]]
    stride = stream["stride"]
    base = stream["offset"] + ch["offset"]
    data = mesh["vertexData"]
    if indices is None:
        indices = range(mesh["vertexCount"])
    import struct
    out = bytearray()
    width = 8 if ch["format"] == 0 else 4
    for i in indices:
        off = base + i * stride
        raw = data[off:off + width]
        if len(raw) != width:
            raise ValueError("UV2 data truncated")
        if ch["format"] == 0:
            vals = struct.unpack("<2f", raw)
        elif ch["format"] == 1:
            vals = struct.unpack("<2e", raw)
        else:
            raise ValueError("UV2 format %d unsupported" % ch["format"])
        out += struct.pack("<2f", *vals)
    return bytes(out)


def slice_mesh(combined, subsets, index_format=0):
    """Return dict with sliced vertexData, indexBuffer, subMeshes, counts."""
    step = 2 if index_format == 0 else 4
    kept = []
    new_subs = []
    new_ib = bytearray()
    for si in subsets:
        sub = combined["subMeshes"][si]
        fv, nv = sub["firstVertex"], sub["vertexCount"]
        kept.extend(range(fv, fv + nv))
        raw = combined["indexBuffer"][sub["firstByte"]:
                                      sub["firstByte"] + sub["indexCount"] * step]
        if len(raw) != sub["indexCount"] * step:
            raise ValueError("submesh %d index range beyond buffer" % si)
        for k in range(0, len(raw), step):
            v = int.from_bytes(raw[k:k + step], "little")
            r = v - fv
            if r < 0 or r >= nv:
                raise ValueError("submesh %d index %d outside %d..%d"
                                 % (si, v, fv, fv + nv))
            new_ib += r.to_bytes(step, "little")
        new_subs.append({
            "firstByte": sum(s["indexCount"] * step for s in new_subs),
            "indexCount": sub["indexCount"],
            "topology": sub["topology"],
            "firstVertex": 0,
            "vertexCount": nv,
            "center": sub["center"],
            "extent": sub["extent"],
        })

    # one blob for all active streams, keeping the stream order
    active = [i for i, s in enumerate(combined["streams"])
              if s["channelMask"] and s["stride"]]
    blob = bytearray()
    new_streams = [dict(s) for s in combined["streams"]]
    for si in active:
        s = combined["streams"][si]
        block = combined["vertexData"][s["offset"]:
                                       s["offset"] + s["stride"] * combined["vertexCount"]]
        if len(block) != s["stride"] * combined["vertexCount"]:
            raise ValueError("stream %d data truncated" % si)
        new_streams[si]["offset"] = len(blob)
        for vi in kept:
            o = vi * s["stride"]
            blob += block[o:o + s["stride"]]
    return {
        "vertexCount": len(kept),
        "vertexData": bytes(blob),
        "indexBuffer": bytes(new_ib),
        "subMeshes": new_subs,
        "streams": new_streams,
    }


def emit_mesh(name, combined, sliced, index_format=0):
    lines = []
    lines.append("%YAML 1.1")
    lines.append("%TAG !u! tag:unity3d.com,2011:")
    lines.append("--- !u!43 &%d" % MESH_FILE_ID)
    lines.append("Mesh:")
    lines.append("  serializedVersion: 8")
    lines.append("  m_ObjectHideFlags: 0")
    lines.append("  m_PrefabParentObject: {fileID: 0}")
    lines.append("  m_PrefabInternal: {fileID: 0}")
    lines.append("  m_Name: %s" % name)
    lines.append("  m_SubMeshes:")
    for s in sliced["subMeshes"]:
        lines.append("  - serializedVersion: 2")
        lines.append("    firstByte: %d" % s["firstByte"])
        lines.append("    indexCount: %d" % s["indexCount"])
        lines.append("    topology: %d" % s["topology"])
        lines.append("    firstVertex: 0")
        lines.append("    vertexCount: %d" % s["vertexCount"])
        lines.append("    localAABB:")
        lines.append("      m_Center: {%s}" % s["center"])
        lines.append("      m_Extent: {%s}" % s["extent"])
    lines.append("  m_Shapes:")
    lines.append("    vertices: []")
    lines.append("    shapes: []")
    lines.append("    channels: []")
    lines.append("    fullWeights: []")
    lines.append("  m_BindPose: []")
    lines.append("  m_BoneNameHashes:")
    lines.append("  m_RootBoneNameHash: 0")
    lines.append("  m_MeshCompression: 0")
    lines.append("  m_StreamCompression: 0")
    lines.append("  m_IsReadable: 1")
    lines.append("  m_KeepVertices: 1")
    lines.append("  m_KeepIndices: 1")
    lines.append("  m_IndexBuffer: %s" % sliced["indexBuffer"].hex())
    lines.append("  m_VertexData:")
    lines.append("    m_CurrentChannels: %d" % combined["currentChannels"])
    lines.append("    m_VertexCount: %d" % sliced["vertexCount"])
    lines.append("    m_Channels:")
    for ch in combined["channels"]:
        lines.append("    - stream: %d" % ch["stream"])
        lines.append("      offset: %d" % ch["offset"])
        lines.append("      format: %d" % ch["format"])
        lines.append("      dimension: %d" % ch["dimension"])
    lines.append("    m_Streams:")
    for s in sliced["streams"]:
        lines.append("    - channelMask: %d" % s["channelMask"])
        lines.append("      offset: %d" % s["offset"])
        lines.append("      stride: %d" % s["stride"])
        lines.append("      dividerOp: %d" % s["dividerOp"])
        lines.append("      frequency: %d" % s["frequency"])
    lines.append("    m_DataSize: %d" % len(sliced["vertexData"]))
    lines.append("    _typelessdata: %s" % sliced["vertexData"].hex())
    return "\n".join(lines) + "\n"


# ------------------------------------------------------------------- scenes

def split_scene(text):
    docs = []
    marks = list(DOC_RE.finditer(text))
    for i, m in enumerate(marks):
        start = m.end()
        end = marks[i + 1].start() if i + 1 < len(marks) else len(text)
        docs.append({"class": int(m.group(1)), "id": int(m.group(2)),
                     "start": start, "end": end})
    return docs


def replace_once(doc, pattern, repl, what):
    new, n = re.subn(pattern, repl, doc)
    if n != 1:
        raise ValueError("%s: expected 1 replacement, got %d" % (what, n))
    return new


def patch_scene(text, docs, renderers):
    by_id = {(d["class"], d["id"]): d for d in docs}
    patches = {}
    for r in renderers:
        fkey = (33, r["filterId"])
        rkey = (23, r["rendererId"])
        if fkey not in by_id or rkey not in by_id:
            raise ValueError("r%d: serialized docs missing" % r["rendererId"])
        fdoc = text[by_id[fkey]["start"]:by_id[fkey]["end"]]
        rdoc = text[by_id[rkey]["start"]:by_id[rkey]["end"]]
        fdoc = replace_once(
            fdoc,
            r"\n  m_Mesh: \{fileID: \d+(?:, guid: [0-9a-f]{32})?, type: \d+\}",
            "\n  m_Mesh: {fileID: %d, guid: %s, type: 2}"
            % (MESH_FILE_ID, r["outputGuid"]),
            "r%d m_Mesh" % r["rendererId"])
        rdoc = replace_once(rdoc, r"\n  m_SubsetIndices: ?[0-9a-fA-F]*",
                            "\n  m_SubsetIndices:",
                            "r%d m_SubsetIndices" % r["rendererId"])
        rdoc = replace_once(
            rdoc,
            r"\n  m_LightmapTilingOffset: \{[^}]*\}",
            "\n  m_LightmapTilingOffset: " + IDENTITY_TILING,
            "r%d m_LightmapTilingOffset" % r["rendererId"])
        patches[by_id[fkey]["start"]] = (by_id[fkey]["end"], fdoc)
        patches[by_id[rkey]["start"]] = (by_id[rkey]["end"], rdoc)
    out = []
    pos = 0
    for d in docs:
        out.append(text[pos:d["start"]])
        if d["start"] in patches:
            out.append(patches[d["start"]][1])
        else:
            out.append(text[d["start"]:d["end"]])
        pos = d["end"]
    out.append(text[pos:])
    return "".join(out)


# -------------------------------------------------------------------- tools

def backup_file(path, backup_root, rel):
    dest = os.path.join(backup_root, rel)
    if os.path.exists(dest):
        return dest
    os.makedirs(os.path.dirname(dest), exist_ok=True)
    shutil.copy2(path, dest)
    return dest


def meta_for(guid):
    return ("fileFormatVersion: 2\n"
            "guid: %s\n"
            "timeCreated: %d\n"
            "licenseType: Free\n"
            "NativeFormatImporter:\n"
            "  name:\n"
            "  userData:\n" % (guid, int(time.time())))


def load_manifest(path):
    return json.load(open(path, encoding="utf-8"))


def scene_manifests(manifests_dir):
    out = []
    for p in sorted(glob.glob(os.path.join(manifests_dir, "*.json"))):
        if os.path.basename(p).startswith("_"):
            continue
        out.append(p)
    return out


def revert(manifest, client, backup_root):
    scene_path = os.path.join(client, manifest["scenePath"])
    rel = manifest["scenePath"]
    backup = os.path.join(backup_root, rel)
    if not os.path.exists(backup):
        print("revert %s: no backup at %s" % (manifest["scene"], backup),
              file=sys.stderr)
        return False
    shutil.copy2(backup, scene_path)
    meta = scene_path + ".meta"
    if os.path.exists(backup + ".meta"):
        shutil.copy2(backup + ".meta", meta)
    removed = 0
    for r in manifest["renderers"]:
        for p in (os.path.join(client, r["outputPath"]),
                  os.path.join(client, r["outputPath"] + ".meta")):
            if os.path.exists(p):
                os.remove(p)
                removed += 1
    scene_dir = os.path.dirname(os.path.join(client, manifest["renderers"][0]["outputPath"]))
    if os.path.isdir(scene_dir) and not os.listdir(scene_dir):
        os.rmdir(scene_dir)
    print("revert %s: restored scene, removed %d generated files"
          % (manifest["scene"], removed))
    return True


def process(manifest_path, client, apply_changes, backup_root):
    m = load_manifest(manifest_path)
    errors = []
    assets = []
    used_guids = {}
    for r in m["renderers"]:
        if r["outputGuid"] in used_guids:
            errors.append("duplicate output GUID for r%d and r%d"
                          % (used_guids[r["outputGuid"]], r["rendererId"]))
        used_guids[r["outputGuid"]] = r["rendererId"]
        path = os.path.join(client, r["meshAssetPath"])
        try:
            combined = parse_mesh_asset(path)
        except Exception as exc:
            errors.append("r%d: combined parse failed: %s" % (r["rendererId"], exc))
            continue
        rec = m["combinedMeshes"][r["meshGuid"]]
        if sha256(channel_bytes(combined, 0)) != rec["positionsHash"]:
            errors.append("r%d: combined positions hash mismatch" % r["rendererId"])
            continue
        try:
            sliced = slice_mesh(combined, r["subsets"])
        except Exception as exc:
            errors.append("r%d: slice failed: %s" % (r["rendererId"], exc))
            continue
        # validate the slice by re-reading its own vertex/index data
        vdata, idata = sliced["vertexData"], sliced["indexBuffer"]
        fake = {"vertexCount": sliced["vertexCount"],
                "channels": combined["channels"],
                "streams": sliced["streams"],
                "vertexData": vdata, "indexBuffer": idata,
                "subMeshes": sliced["subMeshes"]}
        if sha256(channel_bytes(fake, 0)) != r["positionsHash"]:
            errors.append("r%d: sliced positions hash mismatch" % r["rendererId"])
            continue
        uv2 = uv2_float_bytes(fake) if len(fake["channels"]) > 4 else None
        if (sha256(uv2) if uv2 is not None else None) != r["uv2Hash"]:
            errors.append("r%d: sliced UV2 hash mismatch" % r["rendererId"])
            continue
        ok = True
        for si, sub in enumerate(sliced["subMeshes"]):
            raw = idata[sub["firstByte"]:sub["firstByte"] + sub["indexCount"] * 2]
            if sha256(raw) != r["indexHash"][si]:
                errors.append("r%d: sliced index hash mismatch, submesh %d"
                              % (r["rendererId"], si))
                ok = False
                break
        if not ok:
            continue
        if sliced["vertexCount"] != r["vertexCount"]:
            errors.append("r%d: sliced vertex count %d != manifest %d"
                          % (r["rendererId"], sliced["vertexCount"],
                             r["vertexCount"]))
            continue
        assets.append((r, emit_mesh(r["outputName"], combined, sliced)))

    if errors:
        return {"scene": m["scene"], "status": "failed", "errors": errors,
                "assets": 0}

    # read the scene and patch it in memory (idempotency check included)
    scene_path = os.path.join(client, m["scenePath"])
    text = open(scene_path, encoding="utf-8", newline="").read()
    docs = split_scene(text)
    try:
        patched = patch_scene(text, docs, m["renderers"])
    except ValueError as exc:
        return {"scene": m["scene"], "status": "failed",
                "errors": [str(exc)], "assets": 0}

    written = 0
    if apply_changes:
        os.makedirs(backup_root, exist_ok=True)
        backup_file(scene_path, backup_root, m["scenePath"])
        if os.path.exists(scene_path + ".meta"):
            backup_file(scene_path + ".meta", backup_root, m["scenePath"] + ".meta")
        for r, body in assets:
            ap = os.path.join(client, r["outputPath"])
            os.makedirs(os.path.dirname(ap), exist_ok=True)
            with open(ap, "w", encoding="utf-8", newline="") as fh:
                fh.write(body)
            with open(ap + ".meta", "w", encoding="utf-8", newline="") as fh:
                fh.write(meta_for(r["outputGuid"]))
            written += 1
        tmp = scene_path + ".tmp-e5"
        with open(tmp, "w", encoding="utf-8", newline="") as fh:
            fh.write(patched)
        os.replace(tmp, scene_path)
    return {"scene": m["scene"], "status": "ok", "errors": [],
            "assets": len(assets), "written": written,
            "bytes": sum(len(b) for _r, b in assets),
            "sceneBytes": len(patched)}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--client", default="client")
    ap.add_argument("--manifests", default="tools/geometry")
    ap.add_argument("--backups", default="backups")
    ap.add_argument("--scene")
    ap.add_argument("--apply", action="store_true")
    ap.add_argument("--allow-raw-world-space", action="store_true",
                    help="explicitly allow legacy raw-coordinate output (not scene-ready)")
    ap.add_argument("--revert")
    args = ap.parse_args()

    token = None
    paths = scene_manifests(args.manifests)
    if args.scene:
        paths = [p for p in paths if os.path.basename(p) == args.scene + ".json"]
        if not paths:
            print("no manifest for %s" % args.scene, file=sys.stderr)
            return 2
    if not paths:
        print("no manifests in %s" % args.manifests, file=sys.stderr)
        return 2

    if args.revert:
        target = args.revert + ".json"
        paths = [p for p in paths if os.path.basename(p) == target]
        if not paths:
            print("no manifest for %s" % args.revert, file=sys.stderr)
            return 2
        m = load_manifest(paths[0])
        backup_root = os.path.join(args.backups, m["token"])
        return 0 if revert(m, args.client, backup_root) else 1

    if args.apply and not args.allow_raw_world_space:
        print("refusing unsafe raw-space apply: this slicer does not invert renderer "
              "transforms; use BSRecovery.StaticBatchGeometryRecovery505.RecoverAllHeadless",
              file=sys.stderr)
        return 2

    failed = 0
    sum_assets = sum_bytes = 0
    for p in paths:
        m = load_manifest(p)
        token = m["token"]
        backup_root = os.path.join(args.backups, token)
        res = process(p, args.client, args.apply, backup_root)
        sum_assets += res["assets"]
        sum_bytes += res.get("bytes", 0)
        if res["status"] == "ok":
            print("%s %-8s %4d assets %10d bytes%s"
                  % ("WROTE" if args.apply else "ok   ", res["scene"],
                     res["assets"], res.get("bytes", 0),
                     "" if args.apply else " (dry run)"))
        else:
            failed += 1
            print("FAIL %-8s %s" % (res["scene"], res["errors"][0]),
                  file=sys.stderr)
            for e in res["errors"][1:6]:
                print("     %s" % e, file=sys.stderr)
    print("TOTAL scenes=%d assets=%d bytes=%d failed=%d%s"
          % (len(paths), sum_assets, sum_bytes, failed,
             "" if args.apply else " (dry run, nothing written)"))
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
