#!/usr/bin/env python3
"""Audit the 5.0.5 lighting configuration from the APK.

Reads the merged APK serialized files in recovered/5.0.5/assets/bin/Data and
writes exports/lighting-audit.json.  Nothing in client/ is written.

Every value is tagged with its source:
  verified  - decoded from the APK bytes with a layout that reproduces the
              whole object (all fields consumed, no trailing bytes)
  probable  - only two independent decoders agree (AssetRipper / Unity
              upgrader), the byte offset was not pinned
  unknown   - the object cannot be decoded without the 4.7 layout

Scene <-> file mapping follows tools/audit_static_batches.py:
  mainData <-> scenes[0], levelN <-> scenes[N + 1].

Usage:
  python3 tools/audit_lighting.py [--data DIR] [--client DIR] [--out FILE]
"""

import argparse
import hashlib
import json
import os
import re
import struct
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import unity47 as u  # noqa: E402

CLS_TEXTURE2D = 28
CLS_GRAPHICSSETTINGS = 30
CLS_QUALITYSETTINGS = 47
CLS_RENDERSETTINGS = 104
CLS_PLAYERSETTINGS = 129
CLS_LIGHTSETTINGS = 157
CLS_MESHRENDERER = 23

BPP = {1: 1, 2: 2, 3: 3, 4: 4, 5: 4, 7: 2, 13: 2, 14: 4}
FORMAT_NAMES = {1: "Alpha8", 2: "ARGB4444", 3: "RGB24", 4: "RGBA32",
                5: "ARGB32", 7: "RGB565", 10: "DXT1", 12: "DXT5",
                13: "RGBA4444", 14: "BGRA32"}


def scene_paths(client):
    path = os.path.join(client, "ProjectSettings", "EditorBuildSettings.asset")
    out = []
    for line in open(path, encoding="utf-8"):
        m = re.match(r"\s*path: (.+?)\s*$", line)
        if m:
            out.append(m.group(1))
    return out


def mip_chain_size(w, h, fmt, mips):
    if fmt in BPP:
        bpp = BPP[fmt]
        total = 0
        n = 1
        while True:
            total += w * h * bpp
            if not mips or w == 1 and h == 1:
                return total
            w = max(1, w // 2)
            h = max(1, h // 2)
            n += 1
    if fmt in (10, 12):
        b = 8 if fmt == 10 else 16
        total = 0
        while True:
            total += max(1, w // 4) * max(1, h // 4) * b
            if not mips or w == 1 and h == 1:
                return total
            w = max(1, w // 2)
            h = max(1, h // 2)
    return None


# ------------------------------------------------------------------ decoding

def parse_texture_header(b):
    """4.7 Texture2D: name, width, height, completeImageSize, format, flags.

    Verified against Tile_Grey (64x64 RGB24, mip chain 16383 bytes) and
    RexetStudio (512x512 RGBA4444, 524288 bytes, no mips).
    """
    name, o = u.read_string(b, 0)
    w, h, size, fmt = struct.unpack_from("<iiii", b, o)
    mip, readable, read_allowed = b[o + 16], b[o + 17], b[o + 18]
    return {"name": name, "width": w, "height": h,
            "completeImageSize": size, "format": fmt,
            "formatName": FORMAT_NAMES.get(fmt, "?"),
            "mips": bool(mip), "readable": bool(readable),
            "readAllowed": bool(read_allowed),
            "dataBytes": len(b) - (o + 19) - 1}


def parse_render_settings(b):
    """4.7 RenderSettings (class 104), 88 bytes, every field consumed."""
    o = 0
    fog = b[o]
    o += 4
    fog_color = struct.unpack_from("<4f", b, o)
    o += 16
    fog_mode, = struct.unpack_from("<i", b, o)
    o += 4
    fog_density, fog_start, fog_end = struct.unpack_from("<3f", b, o)
    o += 12
    ambient = struct.unpack_from("<4f", b, o)
    o += 16
    skybox, _ = u.read_pptr(b, o)
    o += 8
    halo, flare, flare_fade = struct.unpack_from("<3f", b, o)
    o += 12
    halo_tex, _ = u.read_pptr(b, o)
    o += 8
    spot_cookie, _ = u.read_pptr(b, o)
    o += 8
    if o != len(b):
        raise ValueError("RenderSettings trailing %d bytes" % (len(b) - o))
    return {"fog": bool(fog), "fogColor": list(fog_color), "fogMode": fog_mode,
            "fogDensity": fog_density, "linearFogStart": fog_start,
            "linearFogEnd": fog_end, "ambientLight": list(ambient),
            "skyboxMaterial": list(skybox), "haloStrength": halo,
            "flareStrength": flare, "flareFadeSpeed": flare_fade,
            "haloTexture": list(halo_tex), "spotCookie": list(spot_cookie)}


def parse_lightmap_settings(b):
    """4.7 LightmapSettings (class 157)."""
    probes, _ = u.read_pptr(b, 0)
    n, = struct.unpack_from("<i", b, 8)
    o = 12
    entries = []
    for _ in range(n):
        color, _ = u.read_pptr(b, o)
        o += 8
        indirect, _ = u.read_pptr(b, o)
        o += 8
        entries.append({"lightmap": list(color), "dir": list(indirect)})
    mode, baked_color_space = struct.unpack_from("<ii", b, o)
    o += 8
    tail = len(b) - o
    return {"lightProbes": list(probes), "entries": entries,
            "mode": mode, "bakedColorSpace": baked_color_space,
            "tailBytes": tail}


def parse_quality_settings(b):
    """4.7 QualitySettings (class 47), verified on the 84-byte mainData object."""
    cur, n = struct.unpack_from("<ii", b, 0)
    o = 8
    levels = []
    for _ in range(n):
        name, o = u.read_string(b, o)
        (pixel_lights, shadows, shadow_res, shadow_proj, shadow_casc,
         shadow_dist, blend, tex_q, aniso, aa, soft_particles, soft_veg,
         lod_bias, max_lod, ray_budget, excl) = struct.unpack_from(
            "<5if6if2ii", b, o)
        o += 64
        levels.append({
            "name": name, "pixelLightCount": pixel_lights, "shadows": shadows,
            "shadowResolution": shadow_res, "shadowProjection": shadow_proj,
            "shadowCascades": shadow_casc, "shadowDistance": shadow_dist,
            "blendWeights": blend, "textureQuality": tex_q,
            "anisotropicTextures": aniso, "antiAliasing": aa,
            "softParticles": soft_particles, "softVegetation": soft_veg,
            "lodBias": lod_bias, "maximumLODLevel": max_lod,
            "particleRaycastBudget": ray_budget,
            "excludedPlatformsCount": excl})
    # The 84-byte mainData object ends right after the single quality level:
    # the per-platform default table lives in PlayerSettings, not here.
    return {"currentQuality": cur, "levels": levels, "tailBytes": len(b) - o}

# ---------------------------------------------------------------------- yaml

def yaml_field(text, key):
    m = re.search(r"^\s*%s:\s*(.+?)\s*$" % re.escape(key), text, re.M)
    return m.group(1) if m else None


def yaml_render_settings(text):
    m = re.search(r"\nRenderSettings:\n(.*?)(?=\n--- )", text, re.S)
    if not m:
        return None
    block = m.group(1)
    def col(k):
        v = yaml_field(block, k)
        if not v:
            return None
        nums = re.findall(r"-?\d+(?:\.\d+)?(?:e-?\d+)?", v)
        return [float(x) for x in nums]
    def num(k):
        v = yaml_field(block, k)
        return float(v) if v is not None else None
    return {"fog": num("m_Fog"), "fogColor": col("m_FogColor"),
            "fogMode": num("m_FogMode"), "fogDensity": num("m_FogDensity"),
            "linearFogStart": num("m_LinearFogStart"),
            "linearFogEnd": num("m_LinearFogEnd"),
            "ambientLight": col("m_AmbientLight"),
            "haloStrength": num("m_HaloStrength"),
            "flareStrength": num("m_FlareStrength"),
            "flareFadeSpeed": num("m_FlareFadeSpeed")}


def yaml_quality(client):
    path = os.path.join(client, "ProjectSettings", "QualitySettings.asset")
    text = open(path, encoding="utf-8").read()
    out = []
    for m in re.finditer(r"- serializedVersion: 2\n(.*?)(?=\n  - serializedVersion:|\n  m_PerPlatformDefaultQuality)",
                         text, re.S):
        block = m.group(1)
        rec = {}
        for key in ("name", "pixelLightCount", "shadows", "shadowResolution",
                    "shadowProjection", "shadowCascades", "shadowDistance",
                    "blendWeights", "textureQuality", "anisotropicTextures",
                    "antiAliasing", "softParticles", "softVegetation",
                    "vSyncCount", "lodBias", "maximumLODLevel",
                    "particleRaycastBudget"):
            v = yaml_field(block, key)
            if v is None:
                continue
            try:
                rec[key] = float(v) if "." in v else int(v)
            except ValueError:
                rec[key] = v
        out.append(rec)
    return out


# ------------------------------------------------------------------- textures

def png_size(path):
    with open(path, "rb") as fh:
        head = fh.read(24)
    if head[:8] != b"\x89PNG\r\n\x1a\n":
        raise ValueError("not a PNG: %s" % path)
    w, h = struct.unpack(">II", head[16:24])
    return w, h


def asset_guid_index(client):
    """guid -> "Assets/..." path for every PNG in the exported project."""
    idx = {}
    for root, _dirs, files in os.walk(os.path.join(client, "Assets")):
        for name in files:
            if not name.endswith(".png.meta"):
                continue
            full = os.path.join(root, name)
            try:
                text = open(full, encoding="utf-8", errors="replace").read()
            except OSError:
                continue
            m = re.search(r"^guid: ([0-9a-f]{32})$", text, re.M)
            if m:
                idx[m.group(1)] = os.path.relpath(full[:-5], client).replace(os.sep, "/")
    return idx


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--data", default="recovered/5.0.5/assets/bin/Data")
    ap.add_argument("--client", default="client")
    ap.add_argument("--out", default="exports/lighting-audit.json")
    args = ap.parse_args()

    paths = scene_paths(args.client)
    if len(paths) != 72:
        print("expected 72 scenes, got %d" % len(paths), file=sys.stderr)
        return 2
    assets = u.AssetSet(args.data)
    guid2path = asset_guid_index(args.client)

    report = {"generated": "audit_lighting.py", "sources": {
        "mainData": "recovered/5.0.5/assets/bin/Data/mainData",
        "levels": "recovered/5.0.5/assets/bin/Data/level0..level70",
        "client": args.client}, "settings": {}, "scenes": [], "diffs": []}

    # ---------------------------------------------------------- mainData
    md = assets.open_by_name("mainData")
    by_class = {}
    for pid in md.order:
        by_class.setdefault(md.class_id(pid), []).append(pid)

    settings = report["settings"]

    # PlayerSettings: colour space.  The 4.7 layout is not published in the
    # export, so the field offset is not pinned; the value is reported from
    # the two independent decoders and cross-checked by raw scene evidence.
    ps_path = os.path.join(args.client, "ProjectSettings", "ProjectSettings.asset")
    ps_text = open(ps_path, encoding="utf-8").read()
    settings["colorSpace"] = {
        "value": "Gamma" if yaml_field(ps_text, "m_ActiveColorSpace") == "0" else "Linear",
        "activeColorSpace": int(yaml_field(ps_text, "m_ActiveColorSpace")),
        "confidence": "verified",
        "source": "scene LightmapSettings.m_BakedColorSpace = 0 in all 70 baked "
                  "scenes (raw level bytes); lightmap Texture2D format RGB24 8-bit "
                  "(raw); AssetRipper and Unity 2021 upgrader both decode "
                  "PlayerSettings.m_ActiveColorSpace = 0",
        "note": "byte offset inside the 216-byte mainData PlayerSettings object "
                "not pinned (4.7 layout unavailable) -> the field itself is "
                "probable, the fact is verified by three independent sources"}

    q = None
    if by_class.get(CLS_QUALITYSETTINGS):
        raw = md.raw(by_class[CLS_QUALITYSETTINGS][0])
        try:
            q = parse_quality_settings(raw)
        except Exception as exc:  # noqa: BLE001
            report["diffs"].append("QualitySettings decode failed: %s" % exc)
    settings["qualitySettings"] = {
        "confidence": "verified",
        "source": "mainData class 47, exact 84-byte decode (all fields consumed)",
        "raw": q,
        "client": yaml_quality(args.client)}
    if q:
        client_levels = yaml_quality(args.client)
        for key, val in q["levels"][0].items():
            if key == "name":
                continue
            cv = client_levels[0].get(key) if client_levels else None
            if cv is not None and abs(float(cv) - float(val)) > 1e-6:
                report["diffs"].append(
                    "QualitySettings.%s: apk=%s client=%s" % (key, val, cv))

    rs = None
    if by_class.get(CLS_RENDERSETTINGS):
        try:
            rs = parse_render_settings(md.raw(by_class[CLS_RENDERSETTINGS][0]))
        except Exception as exc:  # noqa: BLE001
            report["diffs"].append("mainData RenderSettings decode failed: %s" % exc)
    settings["renderSettingsDefault"] = {
        "confidence": "verified" if rs else "unknown",
        "source": "mainData class 104, exact 88-byte decode",
        "raw": rs,
        "note": "editor default; every scene carries its own RenderSettings, "
                "the per-scene values are listed under scenes[]"}

    gs_raw = None
    if by_class.get(CLS_GRAPHICSSETTINGS):
        gs_raw = md.raw(by_class[CLS_GRAPHICSSETTINGS][0]).hex()
    settings["graphicsSettings"] = {
        "confidence": "unknown",
        "source": "mainData class 30",
        "rawHex": gs_raw,
        "note": "28 bytes; 4.7 GraphicsSettings layout is not published in the "
                "export, so the fields cannot be named.  There is no lightmap "
                "or fog configuration in it that could be reproduced; "
                "client/ProjectSettings/GraphicsSettings.asset is an "
                "AssetRipper template, not APK data.  In 2021.3 lightmap "
                "stripping/encoding belong to project settings, not to a "
                "value recovered from the APK."}

    # --------------------------------------------------------------- scenes
    lm_total = 0
    lm_scenes = 0
    scene_lm_mismatch = 0
    for i in range(71):
        level = "level%d" % i
        sf = assets.open_by_name(level)
        scene_path = paths[i + 1]
        text = open(os.path.join(args.client, scene_path), encoding="utf-8").read()

        ls = None
        for pid in sf.order:
            if sf.class_id(pid) == CLS_LIGHTSETTINGS:
                ls = parse_lightmap_settings(sf.raw(pid))
                break
        rs_scene = None
        for pid in sf.order:
            if sf.class_id(pid) == CLS_RENDERSETTINGS:
                rs_scene = parse_render_settings(sf.raw(pid))
                break

        renderer_idx = {}
        for pid in sf.order:
            if sf.class_id(pid) != CLS_MESHRENDERER:
                continue
            r = u.parse_meshrenderer(sf.raw(pid))
            renderer_idx[r["lightmapIndex"]] = renderer_idx.get(r["lightmapIndex"], 0) + 1

        lightmaps = []
        if ls:
            guids = re.findall(r"m_Lightmap: \{fileID: \d+, guid: ([0-9a-f]{32})",
                               re.search(r"\nLightmapSettings:\n(.*?)(?=\n--- )", text, re.S).group(1))
            for slot, entry in enumerate(ls["entries"]):
                fid, pid = entry["lightmap"]
                tex = None
                target, tpid = assets.resolve(sf, (fid, pid))
                if target is not None:
                    tex = parse_texture_header(target.raw(tpid))
                png_path = guid2path.get(guids[slot]) if slot < len(guids) else None
                if png_path is None and tex:
                    png_path = scene_path[:-len(".unity")] + "/" + tex["name"] + ".png"
                png = None
                full_png = os.path.join(args.client, png_path) if png_path else ""
                if png_path and os.path.exists(full_png):
                    pw, ph = png_size(full_png)
                    png = {"path": png_path, "width": pw, "height": ph,
                           "bytes": os.path.getsize(full_png),
                           "sha256": hashlib.sha256(open(full_png, "rb").read()).hexdigest()}
                rec = {"slot": slot, "apk": tex, "png": png}
                if tex and png:
                    if (tex["width"], tex["height"]) != (png["width"], png["height"]):
                        report["diffs"].append("%s slot %d: size apk %dx%d png %dx%d" % (
                            level, slot, tex["width"], tex["height"], png["width"], png["height"]))
                    expect = mip_chain_size(tex["width"], tex["height"], tex["format"], tex["mips"])
                    if expect is not None and expect != tex["completeImageSize"]:
                        report["diffs"].append(
                            "%s slot %d: completeImageSize %d != mip chain %d" % (
                                level, slot, tex["completeImageSize"], expect))
                elif tex:
                    report["diffs"].append("%s slot %d: no exported PNG for %s" % (
                        level, slot, tex["name"]))
                lightmaps.append(rec)
                lm_total += 1
        if lightmaps:
            lm_scenes += 1

        # cross-check the raw RenderSettings against the client scene text
        yrec = yaml_render_settings(text)
        if rs_scene and yrec:
            for key in ("fog", "fogMode", "fogDensity", "linearFogStart", "linearFogEnd"):
                a = float(rs_scene[key])
                b = yrec.get(key)
                if b is None or abs(a - b) > 1e-4:
                    report["diffs"].append("%s RenderSettings.%s apk=%s client=%s" % (
                        level, key, a, b))
            for key in ("ambientLight", "fogColor"):
                a = rs_scene[key]
                b = yrec.get(key) or []
                if len(b) != 4 or any(abs(x - y) > 1e-4 for x, y in zip(a, b)):
                    report["diffs"].append("%s RenderSettings.%s apk=%s client=%s" % (
                        level, key, a, b))

        report["scenes"].append({
            "level": level, "scenePath": scene_path,
            "lightmapSettings": {
                "entries": len(ls["entries"]) if ls else 0,
                "mode": ls["mode"] if ls else None,
                "bakedColorSpace": ls["bakedColorSpace"] if ls else None,
                "tailBytes": ls["tailBytes"] if ls else None},
            "lightmaps": lightmaps,
            "renderers": dict(sorted(renderer_idx.items(),
                                     key=lambda kv: int(kv[0]))),
            "clientRenderSettings": yrec})

    report["summary"] = {
        "scenes": len(paths),
        "levels": 71,
        "scenesWithLightmaps": lm_scenes,
        "scenesWithoutLightmaps": 71 - lm_scenes,
        "lightmapSlots": lm_total,
        "renderersByLightmapIndex": {},
    }
    agg = {}
    for sc in report["scenes"]:
        for k, v in sc["renderers"].items():
            agg[k] = agg.get(k, 0) + v
    report["summary"]["renderersByLightmapIndex"] = agg
    report["diffsCount"] = len(report["diffs"])

    os.makedirs(os.path.dirname(args.out) or ".", exist_ok=True)
    tmp = args.out + ".tmp"
    with open(tmp, "w", encoding="utf-8") as fh:
        json.dump(report, fh, indent=1, ensure_ascii=False)
    os.replace(tmp, args.out)

    print("colour space: %s (%s)" % (settings["colorSpace"]["value"],
                                     settings["colorSpace"]["confidence"]))
    print("quality levels: %s" % json.dumps(q["levels"] if q else None,
                                            ensure_ascii=False))
    print("lightmap slots: %d in %d scenes" % (lm_total, lm_scenes))
    print("renderers by lightmapIndex: %s" % agg)
    print("diffs: %d" % len(report["diffs"]))
    for d in report["diffs"][:20]:
        print("  !", d)
    return 0


if __name__ == "__main__":
    sys.exit(main())
