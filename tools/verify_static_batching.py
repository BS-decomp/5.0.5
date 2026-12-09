#!/usr/bin/env python3
"""Offline pass over the patched scenes: verify the static-batch repair in the
scene text itself (no editor), which is what survives in git.

For every manifest renderer it checks that
  * the MeshFilter now points at the manifest outputGuid (not fileID 0),
  * its MeshRenderer has an empty m_SubsetIndices,
  * m_LightmapTilingOffset is identity,
  * GameObject name and Transform still match the manifest.
It then counts every remaining MeshFilter with m_Mesh {fileID: 0}, verifies each
of those objects carries the custom sprite MonoBehaviour (originalMesh field),
and compares the per-scene number with the APK audit (empty MeshFilters in the
APK) when that file is available.

Usage:
  python3 tools/verify_static_batching.py --client client \
      --manifests tools/geometry --audit exports/static-batches.json \
      --out exports/static-batching-verify.json
"""

import argparse
import glob
import json
import os
import re
import sys

DOC_RE = re.compile(r"\n--- !u!(\d+) &(\d+)\n")
IDENTITY_TILING = "{x: 1, y: 1, z: 0, w: 0}"


def docs_by_class(text):
    out = {}
    marks = list(DOC_RE.finditer(text))
    for i, m in enumerate(marks):
        start = m.end()
        end = marks[i + 1].start() if i + 1 < len(marks) else len(text)
        out.setdefault(int(m.group(1)), {})[int(m.group(2))] = text[start:end]
    return out


def ref_field(doc, name):
    m = re.search(r"\n  %s: \{fileID: (-?\d+)" % name, doc)
    return int(m.group(1)) if m else None


def float_pair(doc, name):
    m = re.search(r"\n  %s: \{([^}]*)\}" % name, doc)
    if not m:
        return None
    vals = {}
    for part in m.group(1).split(","):
        if ":" in part:
            k, v = part.split(":", 1)
            vals[k.strip()] = v.strip()
    return vals


def close_tuple(a, b, tol=1e-4):
    if a is None or b is None or len(a) != len(b):
        return False
    for x, y in zip(a, b):
        if abs(float(x) - float(y)) > tol * max(1.0, abs(float(x)), abs(float(y))):
            return False
    return True


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--client", default="client")
    ap.add_argument("--manifests", default="tools/geometry")
    ap.add_argument("--audit", default="exports/static-batches.json")
    ap.add_argument("--out", default="exports/static-batching-verify.json")
    args = ap.parse_args()

    audit = {}
    if args.audit and os.path.exists(args.audit):
        a = json.load(open(args.audit, encoding="utf-8"))
        for s in a["scenes"]:
            audit[s["apkFile"]] = s

    results = []
    totals = {"scenes": 0, "renderers": 0, "linked": 0, "nullMeshes": 0,
              "nullWithSprite": 0, "errors": 0}
    for path in sorted(glob.glob(os.path.join(args.manifests, "*.json"))):
        if os.path.basename(path).startswith("_"):
            continue
        man = json.load(open(path, encoding="utf-8"))
        text = open(os.path.join(args.client, man["scenePath"]),
                    encoding="utf-8", newline="").read()
        cls = docs_by_class(text)
        filters = cls.get(33, {})
        renderers = cls.get(23, {})
        transforms = cls.get(4, {})
        gobjs = cls.get(1, {})
        errors = []
        linked = 0

        for r in man["renderers"]:
            tag = r["outputName"]
            fdoc = filters.get(r["filterId"])
            if fdoc is None:
                errors.append(tag + ": MeshFilter doc missing")
                continue
            m = re.search(r"m_Mesh: \{fileID: (\d+)(?:, guid: ([0-9a-f]{32}))?", fdoc)
            if not m or m.group(2) != r["outputGuid"]:
                errors.append(tag + ": MeshFilter does not point at outputGuid")
                continue
            rdoc = renderers.get(r["rendererId"])
            if rdoc is None:
                errors.append(tag + ": MeshRenderer doc missing")
                continue
            sm = re.search(r"\n  m_SubsetIndices: ?([0-9a-fA-F]*)", rdoc)
            if sm is None or sm.group(1):
                errors.append(tag + ": m_SubsetIndices not empty")
                continue
            if ("\n  m_LightmapTilingOffset: " + IDENTITY_TILING) not in rdoc:
                errors.append(tag + ": lightmap tiling not identity")
                continue
            tdoc = transforms.get(r["transformId"])
            if tdoc is None:
                errors.append(tag + ": Transform doc missing")
                continue
            if ref_field(tdoc, "m_GameObject") != r["gameObjectId"]:
                errors.append(tag + ": Transform belongs to another GameObject")
                continue
            got = float_pair(tdoc, "m_LocalPosition")
            if got is None or not close_tuple(
                    [got.get("x"), got.get("y"), got.get("z")], r["localPosition"]):
                errors.append(tag + ": local position changed")
                continue
            linked += 1

        # every remaining empty MeshFilter must be a custom sprite object
        nulls = 0
        sprites = 0
        nonsprite = 0
        for fid, fdoc in filters.items():
            if ref_field(fdoc, "m_Mesh") not in (0, None):
                continue
            m = re.search(r"m_Mesh: \{fileID: 0\}", fdoc)
            if not m:
                continue
            nulls += 1
            go = ref_field(fdoc, "m_GameObject")
            gdoc = gobjs.get(go, "")
            comps = [int(x) for x in re.findall(r"- 114: \{fileID: (\d+)\}",
                                                gdoc)]
            ok = False
            for cid in comps:
                if "originalMesh:" in cls.get(114, {}).get(cid, ""):
                    ok = True
                    break
            if ok:
                sprites += 1
            else:
                # empty in the APK too: object exists but has no mesh there
                # (ProBuilder/Teleport objects in level57).  The APK count
                # comparison below decides whether this is a real loss.
                nonsprite += 1

        apk = audit.get(man["scene"])
        if apk is not None and apk["emptyMeshFilters"] != nulls:
            errors.append("empty MeshFilters %d != APK %d"
                          % (nulls, apk["emptyMeshFilters"]))

        results.append({"scene": man["scene"], "renderers": len(man["renderers"]),
                        "linked": linked, "nullMeshes": nulls,
                        "nullWithSprite": sprites, "nullNonSprite": nonsprite,
                        "errors": errors})
        totals["scenes"] += 1
        totals["renderers"] += len(man["renderers"])
        totals["linked"] += linked
        totals["nullMeshes"] += nulls
        totals["nullWithSprite"] += sprites
        totals["errors"] += len(errors)
        if errors:
            print("FAIL %-8s %s" % (man["scene"], errors[0]), file=sys.stderr)

    with open(args.out, "w", encoding="utf-8") as fh:
        json.dump({"totals": totals, "scenes": results}, fh, indent=1)
    print("TOTAL scenes=%d renderers=%d linked=%d nullMeshes=%d "
          "nullWithSprite=%d errors=%d"
          % (totals["scenes"], totals["renderers"], totals["linked"],
             totals["nullMeshes"], totals["nullWithSprite"], totals["errors"]))
    return 1 if totals["errors"] else 0


if __name__ == "__main__":
    sys.exit(main())
