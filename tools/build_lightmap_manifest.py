#!/usr/bin/env python3
"""Build the lightmap binding manifest from the APK.

Input (read-only): recovered/5.0.5/assets/bin/Data (merged APK files) and the
AssetRipper-exported project in client/ (only to read the scene paths and the
generated PNG GUIDs).

Output: tools/lightmaps/manifest.json - one record per scene that has a baked
lightmap, and one record per MeshRenderer whose m_LightmapIndex != 255.

The manifest is authoritative: it comes from the APK's own serialized
MeshRenderer.lightmapIndex / m_LightmapTilingOffset, not from what Unity's
importer left behind.

Index semantics (Unity 4, dual lightmaps):
  0..253  straight index into LightmapSettings.lightmaps
  254     kDualLightmapFarIndex - the far lightmap of the same atlas slot
  255     no lightmap

Every scene in 5.0.5 has exactly one lightmap entry and its texture is named
"LightmapFar-0", so 254 resolves to slot 0.  The manifest records both the raw
APK index (index) and the slot the 2021 project must use (slot) so the mapping
is auditable and reversible.

Usage: python3 tools/build_lightmap_manifest.py [--data DIR] [--client DIR] [--out FILE]
"""

import argparse
import json
import os
import re
import struct
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import unity47 as u  # noqa: E402
from audit_lighting import (  # noqa: E402
    CLS_MESHRENDERER, CLS_LIGHTSETTINGS, parse_texture_header, png_size,
    asset_guid_index)

FAR_INDEX = 254
FAR_SLOT = 0
NO_LIGHTMAP = 255


def scene_paths(client):
    path = os.path.join(client, "ProjectSettings", "EditorBuildSettings.asset")
    out = []
    for line in open(path, encoding="utf-8"):
        m = re.match(r"\s*path: (.+?)\s*$", line)
        if m:
            out.append(m.group(1))
    return out


def yaml_lightmap_guids(text):
    """GUID of every lightmap texture referenced by the scene's LightmapSettings."""
    m = re.search(r"\nLightmapSettings:\n(.*?)(?=\n--- )", text, re.S)
    if not m:
        return []
    return re.findall(r"m_Lightmap: \{fileID: \d+, guid: ([0-9a-f]{32})", m.group(1))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--data", default="recovered/5.0.5/assets/bin/Data")
    ap.add_argument("--client", default="client")
    ap.add_argument("--out", default="tools/lightmaps/manifest.json")
    args = ap.parse_args()

    paths = scene_paths(args.client)
    if len(paths) != 72:
        print("expected 72 scenes, got %d" % len(paths), file=sys.stderr)
        return 2
    assets = u.AssetSet(args.data)
    guid2path = asset_guid_index(args.client)

    out = {
        "generated": "build_lightmap_manifest.py",
        "source": "recovered/5.0.5/assets/bin/Data (APK serialized data)",
        "sceneMapping": "mainData -> scenes[0], levelN -> scenes[N+1] "
                        "(tools/audit_static_batches.py)",
        "farIndex": FAR_INDEX,
        "farSlot": FAR_SLOT,
        "noLightmapIndex": NO_LIGHTMAP,
        "scenes": [],
    }

    total_renderers = 0
    bound = 0
    unresolved = []
    scenes_with = 0
    scenes_without = []
    index_hist = {}

    for i in range(71):
        level = "level%d" % i
        sf = assets.open_by_name(level)
        scene_path = paths[i + 1]
        text = open(os.path.join(args.client, scene_path), encoding="utf-8").read()

        ls = None
        gobjs = {}
        for pid in sf.order:
            cls = sf.class_id(pid)
            if cls == CLS_LIGHTSETTINGS:
                ls = sf.raw(pid)
            elif cls == 1:
                try:
                    gobjs[pid] = u.parse_gameobject(sf.raw(pid))
                except Exception:  # noqa: BLE001
                    pass
        if ls is None:
            unresolved.append("%s: no LightmapSettings" % level)
            continue

        count, = struct.unpack_from("<i", ls, 8)
        entries = []
        guids = yaml_lightmap_guids(text)
        if len(guids) != count:
            unresolved.append("%s: raw lightmaps %d != scene YAML %d" % (
                level, count, len(guids)))
        for slot in range(count):
            fid, pid = struct.unpack_from("<ii", ls, 12 + 16 * slot)
            target, tpid = assets.resolve(sf, (fid, pid))
            if target is None:
                unresolved.append("%s slot %d: texture PPtr (%d,%d) unresolved" % (
                    level, slot, fid, pid))
                continue
            tex = parse_texture_header(target.raw(tpid))
            guid = guids[slot] if slot < len(guids) else None
            png_path = guid2path.get(guid) if guid else None
            if png_path is None:
                png_path = scene_path[:-len(".unity")] + "/" + tex["name"] + ".png"
            full = os.path.join(args.client, png_path)
            png = None
            if os.path.exists(full):
                w, h = png_size(full)
                png = {"path": png_path, "width": w, "height": h}
                if (w, h) != (tex["width"], tex["height"]):
                    unresolved.append("%s slot %d: APK texture %dx%d but PNG %dx%d" % (
                        level, slot, tex["width"], tex["height"], w, h))
            else:
                unresolved.append("%s slot %d: no PNG %s" % (level, slot, png_path))
            entries.append({
                "slot": slot, "name": tex["name"],
                "width": tex["width"], "height": tex["height"],
                "format": tex["format"], "formatName": tex["formatName"],
                "mips": tex["mips"], "completeImageSize": tex["completeImageSize"],
                "guid": guids[slot] if slot < len(guids) else None,
                "png": png})

        renderers = []
        for pid in sf.order:
            if sf.class_id(pid) != CLS_MESHRENDERER:
                continue
            try:
                r = u.parse_meshrenderer(sf.raw(pid))
            except Exception:  # noqa: BLE001
                unresolved.append("%s: renderer %d does not parse" % (level, pid))
                continue
            total_renderers += 1
            idx = r["lightmapIndex"]
            index_hist[str(idx)] = index_hist.get(str(idx), 0) + 1
            if idx == NO_LIGHTMAP:
                continue
            if idx == FAR_INDEX:
                slot = FAR_SLOT
            elif idx < count:
                slot = idx
            else:
                unresolved.append("%s: renderer %d lightmapIndex %d out of range "
                                  "(lightmaps=%d)" % (level, pid, idx, count))
                continue
            name = ""
            go = gobjs.get(r["go"][1])
            if go:
                name = go["name"]
            renderers.append({
                "id": pid, "name": name, "index": idx, "slot": slot,
                "scaleOffset": [round(float(v), 6) for v in r["lightmapTilingOffset"]]})
            bound += 1

        if entries:
            scenes_with += 1
        else:
            scenes_without.append(scene_path)
        out["scenes"].append({
            "level": level, "scenePath": scene_path,
            "lightmapsMode": struct.unpack_from("<i", ls, 12 + 16 * count)[0],
            "bakedColorSpace": struct.unpack_from("<i", ls, 12 + 16 * count + 4)[0],
            "lightmaps": entries,
            "rendererCount": sum(1 for p in sf.order if sf.class_id(p) == CLS_MESHRENDERER),
            "boundRenderers": len(renderers),
            "renderers": renderers})

    out["summary"] = {
        "scenes": len(out["scenes"]),
        "scenesWithLightmaps": scenes_with,
        "scenesWithoutLightmaps": len(scenes_without),
        "scenesWithoutLightmapsPaths": scenes_without,
        "meshRenderers": total_renderers,
        "boundRenderers": bound,
        "unboundRenderers": total_renderers - bound,
        "lightmapTextures": sum(len(s["lightmaps"]) for s in out["scenes"]),
        "indexHistogram": index_hist,
        "unresolved": unresolved,
    }

    os.makedirs(os.path.dirname(args.out) or ".", exist_ok=True)
    tmp = args.out + ".tmp"
    with open(tmp, "w", encoding="utf-8") as fh:
        json.dump(out, fh, indent=1, ensure_ascii=False)
    os.replace(tmp, args.out)

    print("scenes %d, with lightmaps %d, without %d" % (
        len(out["scenes"]), scenes_with, len(scenes_without)))
    print("MeshRenderer %d, bound %d, unbound %d" % (
        total_renderers, bound, total_renderers - bound))
    print("lightmap textures %d" % sum(len(s["lightmaps"]) for s in out["scenes"]))
    print("index histogram %s" % index_hist)
    print("unresolved %d" % len(unresolved))
    for x in unresolved[:20]:
        print("  !", x)
    return 0 if not unresolved else 1


if __name__ == "__main__":
    sys.exit(main())
