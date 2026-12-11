#!/usr/bin/env python3
"""Build per-scene static-batch geometry manifests for the 5.0.5 recovery.

Input:  the APK audit (exports/static-batches.json, produced by
        tools/audit_static_batches.py) and the AssetRipper-exported Unity
        project in client/.
Output: tools/geometry/<levelN>.json, one manifest per scene that has static
        batches, plus exports/geometry-validation.json with per-scene check
        results.  Nothing in client/ is written.

Every value in a manifest comes from the APK.  The merged scene file is used
only to find the renderer objects by serialized local file id and to obtain the
exported combined mesh GUID, which is then validated byte-for-byte against the
APK record (positions, UV2, every subset index range).  A scene with any failed
check is not written.

Usage:
  python3 tools/build_geometry_manifests.py \
      --audit exports/static-batches.json --client client \
      --out tools/geometry --validation exports/geometry-validation.json [--write]
"""

import argparse
import glob
import hashlib
import json
import os
import re
import sys

# Channels: 0 position, 1 normal, 2 tangent, 3 uv0, 4 uv1 (the lightmap UV).
CH_POSITION = 0
CH_UV2 = 4
_COMPONENT_SIZE = {0: 4, 1: 2, 2: 4, 3: 4, 4: 4, 5: 4, 6: 2, 7: 1,
                   8: 4, 9: 4, 10: 8}

TOKEN = "20261209-e5-7c41a9d3"


def sha256(b):
    return hashlib.sha256(b).hexdigest()


def f32_bytes(values):
    import struct
    out = bytearray()
    for v in values:
        out += struct.pack("<3f", float(v[0]), float(v[1]), float(v[2]))
    return bytes(out)


# --------------------------------------------------------------------- scene

DOC_RE = re.compile(r"\n--- !u!(\d+) &(\d+)\n")


def scene_docs(path):
    text = open(path, encoding="utf-8").read()
    out = []
    marks = list(DOC_RE.finditer(text))
    for i, m in enumerate(marks):
        start = m.end()
        end = marks[i + 1].start() if i + 1 < len(marks) else len(text)
        out.append((int(m.group(1)), int(m.group(2)), text[start:end]))
    return text, out


def int_field(doc, name):
    m = re.search(r"\n  %s: (-?\d+)" % name, doc)
    return int(m.group(1)) if m else None


def ref_field(doc, name):
    m = re.search(r"\n  %s: \{fileID: (-?\d+)" % name, doc)
    return int(m.group(1)) if m else None


def obj_field(doc, name, keys):
    m = re.search(r"\n  %s: \{([^}]*)\}" % name, doc)
    if not m:
        return None
    d = {}
    for part in m.group(1).split(","):
        if ":" in part:
            k, v = part.split(":", 1)
            d[k.strip()] = v.strip()
    return tuple(d.get(k) for k in keys)


def float_field(doc, name, keys):
    raw = obj_field(doc, name, keys)
    if raw is None or any(v is None for v in raw):
        return None
    return tuple(float(v) for v in raw)


def name_field(doc):
    m = re.search(r"\n  m_Name: ?(.*)", doc)
    if not m:
        return None
    s = m.group(1).strip()
    if len(s) >= 2 and s[0] == s[-1] and s[0] in "'\"":
        s = s[1:-1]
    return s


def hex_field(text, name):
    m = re.search(r"\n\s*%s: ?([0-9a-fA-F]*)" % re.escape(name), text)
    if not m:
        return None
    s = m.group(1)
    # Unity writes one long line, but accept continuation lines of hex too.
    if len(s) % 2:
        raise ValueError("odd hex length for %s" % name)
    return bytes.fromhex(s)


# --------------------------------------------------------------- mesh asset

def parse_mesh_asset(path):
    t = open(path, encoding="utf-8").read()
    vc = int(re.search(r"m_VertexCount: (\d+)", t).group(1))
    chans = []
    blk = re.search(r"m_Channels:\n((?:    - .*\n(?:      .*\n)*)*)", t).group(1)
    for b in re.findall(r"- stream: (\d+)\n\s+offset: (\d+)\n\s+format: (\d+)\n"
                        r"\s+dimension: (\d+)", blk):
        chans.append({"stream": int(b[0]), "offset": int(b[1]),
                      "format": int(b[2]), "dimension": int(b[3])})
    streams = []
    blk = re.search(r"m_Streams:\n((?:    - .*\n(?:      .*\n)*)*)", t).group(1)
    for b in re.findall(r"- channelMask: (\d+)\n\s+offset: (\d+)\n\s+stride: (\d+)",
                        blk):
        streams.append({"channelMask": int(b[0]), "offset": int(b[1]),
                        "stride": int(b[2])})
    data = hex_field(t, "_typelessdata")
    ib = hex_field(t, "m_IndexBuffer")
    subs = []
    for b in re.findall(r"firstByte: (\d+)\n\s+indexCount: (\d+)\n\s+topology: "
                        r"(\d+)\n\s+firstVertex: (\d+)\n\s+vertexCount: (\d+)", t):
        subs.append({"firstByte": int(b[0]), "indexCount": int(b[1]),
                     "topology": int(b[2]), "firstVertex": int(b[3]),
                     "vertexCount": int(b[4])})
    return {"vertexCount": vc, "channels": chans, "streams": streams,
            "vertexData": data, "indexBuffer": ib, "subMeshes": subs,
            "currentChannels": int(re.search(r"m_CurrentChannels: (\d+)",
                                             t).group(1))}


def channel_bytes(mesh, ci, indices=None):
    """Raw bytes of one channel for the given vertex indices (or all)."""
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
            raise ValueError("channel %d offset out of vertex data" % ci)
        out += data[off:off + width]
    return bytes(out)


def uv2_float_bytes(mesh, indices):
    """UV2 as float32 pairs: Unity returns uv2 as floats even when stored as
    half floats, so hashes are compared in that normalized form."""
    ch = mesh["channels"][CH_UV2]
    if ch["dimension"] != 2:
        raise ValueError("UV2 dimension %d" % ch["dimension"])
    stream = mesh["streams"][ch["stream"]]
    stride = stream["stride"]
    base = stream["offset"] + ch["offset"]
    data = mesh["vertexData"]
    out = bytearray()
    import struct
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


def index_bytes(ib, sub, index_format):
    step = 2 if index_format == 0 else 4
    lo = sub["firstByte"]
    hi = lo + sub["indexCount"] * step
    if hi > len(ib):
        raise ValueError("index range %d..%d beyond buffer %d" % (lo, hi, len(ib)))
    return ib[lo:hi]


def indices_of(raw, index_format):
    if index_format == 0:
        return [int.from_bytes(raw[i:i + 2], "little")
                for i in range(0, len(raw), 2)]
    return [int.from_bytes(raw[i:i + 4], "little")
            for i in range(0, len(raw), 4)]


def normalized_index_bytes(raw, index_format, base):
    vals = indices_of(raw, index_format)
    out = bytearray()
    for v in vals:
        r = v - base
        if r < 0:
            raise ValueError("index %d below firstVertex %d" % (v, base))
        if index_format == 0:
            if r > 0xFFFF:
                raise ValueError("index %d does not fit 16 bits" % r)
            out += r.to_bytes(2, "little")
        else:
            out += r.to_bytes(4, "little")
    return bytes(out)


# ------------------------------------------------------------------ project

def guid_index(client):
    index = {}
    for meta in glob.glob(os.path.join(client, "Assets", "**", "*.asset.meta"),
                          recursive=True):
        try:
            t = open(meta, encoding="utf-8").read()
        except OSError:
            continue
        m = re.search(r"^guid: ([0-9a-f]{32})$", t, re.M)
        if m:
            index[m.group(1)] = meta[:-5]
    return index


def all_guids(client):
    guids = set()
    for meta in glob.glob(os.path.join(client, "Assets", "**", "*.meta"),
                          recursive=True):
        try:
            t = open(meta, encoding="utf-8").read()
        except OSError:
            continue
        m = re.search(r"^guid: ([0-9a-f]{32})$", t, re.M)
        if m:
            guids.add(m.group(1))
    return guids


def close(a, b, tol=1e-4):
    return abs(a - b) <= tol * max(1.0, abs(a), abs(b))


def close_tuple(a, b):
    return a is not None and b is not None and len(a) == len(b) and \
        all(close(float(x), float(y)) for x, y in zip(a, b))


# ----------------------------------------------------------------- manifest

def build_scene(apk, meshes, client, guid2path, backups=None):
    """Validate one scene.  Returns (manifest or None, errors, stats)."""
    scene_path = os.path.join(client, apk["scenePath"])
    if backups:
        pristine = os.path.join(backups, TOKEN, apk["scenePath"])
        if os.path.exists(pristine):
            scene_path = pristine
    text, docs = scene_docs(scene_path)
    by_class = {}
    for cls, did, doc in docs:
        by_class.setdefault(cls, {})[did] = doc

    gobjs = by_class.get(1, {})
    transforms = by_class.get(4, {})
    filters = by_class.get(33, {})
    renderers = by_class.get(23, {})

    # joins by GameObject id
    filter_by_go, transform_by_go = {}, {}
    for fid, doc in filters.items():
        go = ref_field(doc, "m_GameObject")
        filter_by_go[go] = (fid, doc)
    for tid, doc in transforms.items():
        go = ref_field(doc, "m_GameObject")
        transform_by_go[go] = (tid, doc)

    apk_renderers = {r["rendererId"]: r for r in apk["subsetRenderers"]}
    export_subset_ids = set()
    for rid, doc in renderers.items():
        m = re.search(r"\n  m_SubsetIndices: ?([0-9a-fA-F]*)", doc)
        if m and m.group(1):
            export_subset_ids.add(rid)

    errors = []
    stats = {"renderers": 0, "vertices": 0, "subsets": 0, "multi": 0}
    if export_subset_ids != set(apk_renderers):
        missing = sorted(set(apk_renderers) - export_subset_ids)[:8]
        extra = sorted(export_subset_ids - set(apk_renderers))[:8]
        errors.append("renderer set mismatch: missing in export %s, extra %s"
                      % (missing, extra))

    mesh_cache = {}
    combined = {}
    entries = []
    for rid in sorted(apk_renderers):
        a = apk_renderers[rid]
        doc = renderers.get(rid)
        if doc is None:
            continue
        go_id = ref_field(doc, "m_GameObject")
        if go_id != a["gameObjectId"]:
            errors.append("r%d: GameObject %s != APK %s"
                          % (rid, go_id, a["gameObjectId"]))
            continue

        # subsets
        m = re.search(r"\n  m_SubsetIndices: ?([0-9a-fA-F]*)", doc)
        hexs = m.group(1) if m else ""
        if len(hexs) % 8:
            errors.append("r%d: subset hex length %d" % (rid, len(hexs)))
            continue
        export_subsets = [int.from_bytes(bytes.fromhex(hexs[i:i + 8]), "little")
                          for i in range(0, len(hexs), 8)] if hexs else []
        if export_subsets != a["subsets"]:
            errors.append("r%d: subsets %s != APK %s"
                          % (rid, export_subsets, a["subsets"]))
            continue

        # material count
        mm = re.search(r"\n  m_Materials:\n((?:  - .*\n)*)", doc)
        export_materials = len(re.findall(r"^  - ", mm.group(1), re.M)) if mm else 0
        if export_materials != a["materialCount"]:
            errors.append("r%d: material count %d != APK %d"
                          % (rid, export_materials, a["materialCount"]))
            continue

        # transform
        tr = transform_by_go.get(go_id)
        if not tr:
            errors.append("r%d: no Transform for GameObject %d" % (rid, go_id))
            continue
        tid, tdoc = tr
        if ref_field(tdoc, "m_GameObject") != go_id:
            errors.append("r%d: transform GameObject mismatch" % rid)
            continue
        if not close_tuple(float_field(tdoc, "m_LocalPosition", ("x", "y", "z")),
                           a["localPosition"]):
            errors.append("r%d: local position mismatch" % rid)
            continue
        if not close_tuple(float_field(tdoc, "m_LocalRotation",
                                       ("x", "y", "z", "w")),
                           a["localRotation"]):
            errors.append("r%d: local rotation mismatch" % rid)
            continue
        if not close_tuple(float_field(tdoc, "m_LocalScale", ("x", "y", "z")),
                           a["localScale"]):
            errors.append("r%d: local scale mismatch" % rid)
            continue

        # object name
        export_name = name_field(gobjs.get(go_id, ""))
        if export_name != a["objectName"]:
            errors.append("r%d: name %r != APK %r"
                          % (rid, export_name, a["objectName"]))
            continue

        # mesh reference
        fl = filter_by_go.get(go_id)
        if not fl:
            errors.append("r%d: no MeshFilter for GameObject %d" % (rid, go_id))
            continue
        fid, fdoc = fl
        fm = re.search(r"\n  m_Mesh: \{fileID: (\d+)(?:, guid: ([0-9a-f]{32}))?",
                       fdoc)
        if not fm:
            errors.append("r%d: unparsable m_Mesh" % rid)
            continue
        if fm.group(1) == "0" or not fm.group(2):
            errors.append("r%d: empty mesh GUID in export" % rid)
            continue
        guid = fm.group(2)
        mesh_asset = guid2path.get(guid)
        if not mesh_asset:
            errors.append("r%d: GUID %s resolves to no asset" % (rid, guid))
            continue

        # combined mesh identity and hash
        key = a["meshKey"]
        rec = meshes.get(key)
        if not rec or "error" in rec:
            errors.append("r%d: APK mesh %s has no record" % (rid, key))
            continue
        if guid not in mesh_cache:
            try:
                mesh = parse_mesh_asset(mesh_asset)
            except Exception as exc:
                errors.append("r%d: mesh asset parse failed: %s" % (rid, exc))
                continue
            mesh_cache[guid] = mesh
        mesh = mesh_cache[guid]
        if mesh["vertexCount"] != rec["vertexCount"]:
            errors.append("r%d: vertex count %d != APK %d"
                          % (rid, mesh["vertexCount"], rec["vertexCount"]))
            continue
        if len(mesh["subMeshes"]) != len(rec["subMeshes"]):
            errors.append("r%d: submesh count %d != APK %d"
                          % (rid, len(mesh["subMeshes"]), len(rec["subMeshes"])))
            continue
        if sha256(channel_bytes(mesh, CH_POSITION)) != rec["positionsHash"]:
            errors.append("r%d: combined positions hash mismatch" % rid)
            continue
        uv2 = channel_bytes(mesh, CH_UV2) if len(mesh["channels"]) > CH_UV2 else None
        if (sha256(uv2) if uv2 is not None else None) != rec["uv2Hash"]:
            errors.append("r%d: combined UV2 hash mismatch" % rid)
            continue
        for si, sub in enumerate(mesh["subMeshes"]):
            raw = index_bytes(mesh["indexBuffer"], sub, rec["indexFormat"])
            if sha256(raw) != rec["indexHashes"][si]:
                errors.append("r%d: combined index hash mismatch, submesh %d"
                              % (rid, si))
                break
        else:
            # slice geometry hashes, computed from the validated export mesh
            pos_parts, uv2_parts, idx_hashes = [], [], []
            base = 0
            nv = 0
            ok = True
            for si in a["subsets"]:
                if si < 0 or si >= len(mesh["subMeshes"]):
                    errors.append("r%d: subset %d out of range" % (rid, si))
                    ok = False
                    break
                sub = mesh["subMeshes"][si]
                ids = range(sub["firstVertex"],
                            sub["firstVertex"] + sub["vertexCount"])
                pos_parts.append(channel_bytes(mesh, CH_POSITION, ids))
                if uv2 is not None:
                    uv2_parts.append(uv2_float_bytes(mesh, ids))
                raw = index_bytes(mesh["indexBuffer"], sub, rec["indexFormat"])
                try:
                    idx_hashes.append(
                        sha256(normalized_index_bytes(raw, rec["indexFormat"],
                                                      sub["firstVertex"])))
                except ValueError as exc:
                    errors.append("r%d: submesh %d %s" % (rid, si, exc))
                    ok = False
                    break
                base += sub["vertexCount"]
                nv += sub["vertexCount"]
            if not ok:
                continue

            combined.setdefault(guid, {
                "guid": guid,
                "assetPath": os.path.relpath(mesh_asset, client),
                "vertexCount": mesh["vertexCount"],
                "subMeshCount": len(mesh["subMeshes"]),
                "stride": mesh["streams"][mesh["channels"][0]["stream"]]["stride"],
                "positionsHash": rec["positionsHash"],
                "uv2Hash": rec["uv2Hash"],
            })
            out_guid = hashlib.md5(("bs505-e5:%s:%d" % (apk["apkFile"], rid))
                                   .encode()).hexdigest()
            entries.append({
                "rendererId": rid,
                "filterId": fid,
                "transformId": tid,
                "gameObjectId": go_id,
                "objectName": a["objectName"],
                "meshGuid": guid,
                "meshAssetPath": os.path.relpath(mesh_asset, client),
                "meshKey": key,
                "vertexCount": nv,
                "subMeshCount": len(a["subsets"]),
                "batchRootId": a["batchRootId"],
                "subsets": a["subsets"],
                "materialCount": a["materialCount"],
                "lightmapIndex": a["lightmapIndex"],
                "lightmapScaleOffset": a["lightmapScaleOffset"],
                "localPosition": a["localPosition"],
                "localRotation": a["localRotation"],
                "localScale": a["localScale"],
                "positionsHash": sha256(b"".join(pos_parts)),
                "uv2Hash": sha256(b"".join(uv2_parts)) if uv2 is not None else None,
                "indexHash": idx_hashes,
                "outputPath": "Assets/RecoveredGeometry/%s/%s/Renderer-%d.asset"
                              % (TOKEN, os.path.basename(apk["scenePath"])[:-6],
                                 rid),
                "outputName": "Renderer-%d" % rid,
                "outputGuid": out_guid,
            })
            stats["renderers"] += 1
            stats["vertices"] += nv
            stats["subsets"] += len(a["subsets"])
            if len(a["subsets"]) > 1:
                stats["multi"] += 1

    manifest = None
    if not errors:
        manifest = {
            "scene": apk["apkFile"],
            "scenePath": apk["scenePath"],
            "token": TOKEN,
            "generatedFrom": "recovered/5.0.5/assets/bin/Data",
            "rendererCount": len(entries),
            "vertexCount": stats["vertices"],
            "combinedMeshes": combined,
            "renderers": entries,
        }
    return manifest, errors, stats


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--audit", default="exports/static-batches.json")
    ap.add_argument("--client", default="client")
    ap.add_argument("--out", default="tools/geometry")
    ap.add_argument("--validation", default="exports/geometry-validation.json")
    ap.add_argument("--scene", help="only this APK level file")
    ap.add_argument("--backups", default="backups",
                    help="pristine scene copies taken before patching")
    ap.add_argument("--write", action="store_true",
                    help="write manifests (default: validate only)")
    args = ap.parse_args()

    audit = json.load(open(args.audit, encoding="utf-8"))
    guid2path = guid_index(args.client)
    existing = all_guids(args.client)

    results = []
    failed = 0
    total = {"scenes": 0, "renderers": 0, "vertices": 0, "subsets": 0,
             "multi": 0, "meshes": 0}
    for apk in audit["scenes"]:
        if not apk["subsetRenderers"]:
            continue
        if args.scene and apk["apkFile"] != args.scene:
            continue
        manifest, errors, stats = build_scene(apk, audit["meshes"], args.client,
                                               guid2path, args.backups)
        total["scenes"] += 1
        total["renderers"] += stats["renderers"]
        total["vertices"] += stats["vertices"]
        total["subsets"] += stats["subsets"]
        total["multi"] += stats["multi"]
        total["meshes"] += len(manifest["combinedMeshes"]) if manifest else 0
        status = {"scene": apk["apkFile"], "path": apk["scenePath"],
                  "renderers": stats["renderers"], "vertices": stats["vertices"],
                  "errors": errors}
        if errors:
            failed += 1
            status["status"] = "failed"
            print("FAIL %-8s %d renderers, %d errors: %s"
                  % (apk["apkFile"], stats["renderers"], len(errors), errors[0]),
                  file=sys.stderr)
        else:
            status["status"] = "ok"
            print("ok   %-8s %3d renderers %7d vertices %3d combined meshes"
                  % (apk["apkFile"], stats["renderers"], stats["vertices"],
                     len(manifest["combinedMeshes"])))
            if args.write:
                os.makedirs(args.out, exist_ok=True)
                path = os.path.join(args.out, apk["apkFile"] + ".json")
                tmp = path + ".tmp"
                with open(tmp, "w", encoding="utf-8") as fh:
                    json.dump(manifest, fh, indent=1, sort_keys=False)
                os.replace(tmp, path)
                status["manifest"] = path
        results.append(status)

    os.makedirs(os.path.dirname(args.validation) or ".", exist_ok=True)
    report = {"token": TOKEN, "scenes": results, "totals": total,
              "failedScenes": failed}
    with open(args.validation, "w", encoding="utf-8") as fh:
        json.dump(report, fh, indent=1)
    print("TOTAL scenes=%d renderers=%d vertices=%d subsets=%d multi=%d "
          "combinedMeshes=%d failed=%d"
          % (total["scenes"], total["renderers"], total["vertices"],
             total["subsets"], total["multi"], total["meshes"], failed))
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
