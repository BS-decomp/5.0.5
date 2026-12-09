#!/usr/bin/env python3
"""Offline audit of Unity 4.7 static batches in the 5.0.5 APK.

Reads the merged APK files in recovered/5.0.5/assets/bin/Data (read-only, no
project writes).  For every scene in EditorBuildSettings it finds MeshRenderers
with a non-empty m_SubsetIndices, resolves the combined mesh by serialized local
file id (fileID > 0 -> externals[fileID-1]), and records vertex/index hashes.
Also counts MeshFilters with an empty m_Mesh, which is the baseline the repair
has to drive to zero.

Combined meshes are shared by many renderers, so they are stored once under
"meshes" and referenced by key "<apkFile>:<pathID>".

Usage:
  python3 tools/audit_static_batches.py \
      --data recovered/5.0.5/assets/bin/Data \
      --client client \
      --out exports/static-batches.json
"""

import argparse
import hashlib
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from unity47 import (AssetSet, CLS_GAMEOBJECT, CLS_MESHFILTER,
                     CLS_MESHRENDERER, CLS_TRANSFORM, parse_gameobject,
                     parse_mesh, parse_meshfilter, parse_meshrenderer,
                     parse_transform)

_CHANNEL_COMPONENT_SIZE = {0: 4, 1: 2, 2: 4, 3: 4, 4: 4, 5: 4, 6: 2, 7: 1,
                           8: 4, 9: 4, 10: 8}


def sha256(b):
    return hashlib.sha256(b).hexdigest()


def channel_bytes(mesh, slot):
    """Raw per-vertex bytes of one vertex channel, in vertex order."""
    channels = mesh["channels"]
    if len(channels) <= slot:
        return None
    ch = channels[slot]
    stream = mesh["streams"][ch["stream"]]
    stride = stream["stride"]
    if stride == 0:
        return None
    off = stream["offset"] + ch["offset"]
    width = ch["dimension"] * _CHANNEL_COMPONENT_SIZE[ch["format"]]
    data = mesh["vertexData"]
    if mesh["vertexCount"] * stride > len(data):
        raise ValueError("vertex data too short: %d vertices, stride %d, %d bytes"
                         % (mesh["vertexCount"], stride, len(data)))
    out = bytearray()
    for i in range(mesh["vertexCount"]):
        base = off + i * stride
        out += data[base:base + width]
    return bytes(out)


def mesh_record(mesh):
    pos = channel_bytes(mesh, 0)
    uv0 = channel_bytes(mesh, 3)
    uv2 = channel_bytes(mesh, 4)
    ib = mesh["indexBuffer"]
    rec = {
        "name": mesh["name"],
        "vertexCount": mesh["vertexCount"],
        "indexFormat": mesh["indexFormat"],
        "currentChannels": mesh["currentChannels"],
        "indexBufferSize": len(ib),
        "positionsHash": sha256(pos) if pos is not None else None,
        "uv0Hash": sha256(uv0) if uv0 is not None else None,
        "uv2Hash": sha256(uv2) if uv2 is not None else None,
        "channels": mesh["channels"],
        "streams": mesh["streams"],
        "subMeshes": mesh["submeshes"],
        "indexHashes": [],
    }
    step = 2 if mesh["indexFormat"] == 0 else 4
    for s in mesh["submeshes"]:
        if s["firstByte"] + s["indexCount"] * step > len(ib):
            rec["indexHashes"].append(None)
            continue
        rec["indexHashes"].append(
            sha256(ib[s["firstByte"]:s["firstByte"] + s["indexCount"] * step]))
    return rec


def scene_order(client):
    """Ordered scene paths from EditorBuildSettings.asset."""
    path = os.path.join(client, "ProjectSettings", "EditorBuildSettings.asset")
    paths = []
    with open(path, encoding="utf-8") as fh:
        for line in fh:
            m = re.match(r"\s*path: (.+?)\s*$", line)
            if m:
                paths.append(m.group(1))
    return paths


def scan_file(assets, sf, scene_name, meshes):
    gobjs, transforms, filters, renderers = {}, {}, {}, {}
    for pid in sf.order:
        cls = sf.class_id(pid)
        b = sf.raw(pid)
        try:
            if cls == CLS_GAMEOBJECT:
                gobjs[pid] = parse_gameobject(b)
            elif cls == CLS_TRANSFORM:
                transforms[pid] = parse_transform(b)
            elif cls == CLS_MESHFILTER:
                filters[pid] = parse_meshfilter(b)
            elif cls == CLS_MESHRENDERER:
                renderers[pid] = parse_meshrenderer(b)
        except Exception:
            continue

    filter_by_go = {v["go"][1]: (pid, v) for pid, v in filters.items()}
    transform_by_go = {v["go"][1]: (pid, v) for pid, v in transforms.items()}

    empty_filters = [(pid, v) for pid, v in filters.items() if v["mesh"][1] == 0]
    empty_go = {v["go"][1] for _pid, v in empty_filters}
    subset_go = {v["go"][1] for v in renderers.values() if v["subsets"]}

    out_renderers = []
    for rid, r in sorted(renderers.items()):
        if not r["subsets"]:
            continue
        go_id = r["go"][1]
        go = gobjs.get(go_id)
        tr = transform_by_go.get(go_id)
        fl = filter_by_go.get(go_id)
        rec = {
            "rendererId": rid,
            "filterId": fl[0] if fl else None,
            "transformId": tr[0] if tr else None,
            "gameObjectId": go_id,
            "objectName": go["name"] if go else None,
            "subsets": r["subsets"],
            "materialCount": len(r["materials"]),
            "lightmapIndex": r["lightmapIndex"],
            "lightmapScaleOffset": list(r["lightmapTilingOffset"]),
            "batchRootId": r["staticBatchRoot"][1],
            "localPosition": list(tr[1]["position"]) if tr else None,
            "localRotation": list(tr[1]["rotation"]) if tr else None,
            "localScale": list(tr[1]["scale"]) if tr else None,
        }
        if not fl:
            rec["error"] = "no MeshFilter for GameObject"
            out_renderers.append(rec)
            continue
        mesh_pptr = fl[1]["mesh"]
        rec["meshFileId"] = mesh_pptr[0]
        rec["meshPathId"] = mesh_pptr[1]
        target, mpid = assets.resolve(sf, mesh_pptr)
        if target is None:
            rec["error"] = "mesh reference does not resolve"
            out_renderers.append(rec)
            continue
        key = "%s:%d" % (os.path.basename(target.path), mpid)
        rec["meshKey"] = key
        if key not in meshes:
            try:
                meshes[key] = mesh_record(parse_mesh(target.raw(mpid)))
            except Exception as exc:
                meshes[key] = {"error": "mesh parse failed: %s" % exc}
        if "error" in meshes[key]:
            rec["error"] = meshes[key]["error"]
        out_renderers.append(rec)

    return {
        "scenePath": scene_name,
        "gameObjects": len(gobjs),
        "rendererCount": len(renderers),
        "renderersWithSubsets": len(out_renderers),
        "subsetInstances": sum(len(r["subsets"]) for r in renderers.values()),
        "meshFilters": len(filters),
        "emptyMeshFilters": len(empty_filters),
        "emptyMeshFiltersWithSubsets": len(empty_go & subset_go),
        "subsetRenderers": out_renderers,
    }


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--data", default="recovered/5.0.5/assets/bin/Data")
    ap.add_argument("--client", default="client")
    ap.add_argument("--out", default="exports/static-batches.json")
    args = ap.parse_args()

    scenes = scene_order(args.client)
    if len(scenes) != 72:
        print("expected 72 build scenes, got %d" % len(scenes), file=sys.stderr)
        return 2

    assets = AssetSet(args.data)
    files = [("mainData", scenes[0])]
    for i in range(0, 71):
        files.append(("level%d" % i, scenes[i + 1]))

    report = {"scenes": [], "meshes": {}, "totals": {}, "problems": []}
    meshes = report["meshes"]
    tot = dict(scenes=0, rendererCount=0, renderersWithSubsets=0,
               subsetInstances=0, meshFilters=0, emptyMeshFilters=0,
               emptyMeshFiltersWithSubsets=0)
    for fname, scene_path in files:
        sf = assets.open(os.path.join(args.data, fname))
        rec = scan_file(assets, sf, scene_path, meshes)
        rec["apkFile"] = fname
        report["scenes"].append(rec)
        tot["scenes"] += 1
        for k in ("rendererCount", "renderersWithSubsets", "subsetInstances",
                  "meshFilters", "emptyMeshFilters", "emptyMeshFiltersWithSubsets"):
            tot[k] += rec[k]
        for r in rec["subsetRenderers"]:
            if "error" in r:
                report["problems"].append(
                    [fname, r["rendererId"], r["error"]])
    report["totals"] = tot

    os.makedirs(os.path.dirname(args.out) or ".", exist_ok=True)
    tmp = args.out + ".tmp"
    with open(tmp, "w", encoding="utf-8") as fh:
        json.dump(report, fh, indent=1, sort_keys=False)
    os.replace(tmp, args.out)
    print("scenes=%d renderers=%d withSubsets=%d subsetInstances=%d "
          "meshFilters=%d emptyMeshFilters=%d emptyWithSubsets=%d "
          "meshes=%d problems=%d"
          % (tot["scenes"], tot["rendererCount"], tot["renderersWithSubsets"],
             tot["subsetInstances"], tot["meshFilters"],
             tot["emptyMeshFilters"], tot["emptyMeshFiltersWithSubsets"],
             len(meshes), len(report["problems"])))
    for p in report["problems"][:20]:
        print("PROBLEM", p, file=sys.stderr)
    return 0


if __name__ == "__main__":
    sys.exit(main())
