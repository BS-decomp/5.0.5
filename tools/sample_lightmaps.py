#!/usr/bin/env python3
"""Sample lightmap PNGs with an independent decoder (Pillow).

The coordinates are given in PNG pixel space (origin top-left).  The Unity
probe (client/Assets/Editor/BSRecovery/LightmapProbe.cs) samples the same
texels, converting row r to Unity's bottom-left origin with y = height - 1 - r.

Output: exports/lightmap-samples.json
"""

import argparse
import hashlib
import json
import os
import struct
import sys

from PIL import Image

POINTS = [(1, 1), (512, 256), (1023, 1023), (700, 300)]


def png_size(path):
    with open(path, "rb") as fh:
        head = fh.read(24)
    w, h = struct.unpack(">II", head[16:24])
    return w, h


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--manifest", default="tools/lightmaps/manifest.json")
    ap.add_argument("--client", default="client")
    ap.add_argument("--out", default="exports/lightmap-samples.json")
    args = ap.parse_args()

    man = json.load(open(args.manifest, encoding="utf-8"))
    out = {"decoder": "Pillow " + Image.__version__, "points": POINTS, "textures": []}
    seen = set()
    for scene in man["scenes"]:
        for lm in scene["lightmaps"]:
            rel = lm["png"]["path"]
            if rel in seen:
                continue
            seen.add(rel)
            path = os.path.join(args.client, rel)
            im = Image.open(path).convert("RGBA")
            w, h = im.size
            px = im.load()
            samples = [list(px[x, y]) for x, y in POINTS]
            out["textures"].append({
                "path": rel, "width": w, "height": h,
                "sha256": hashlib.sha256(open(path, "rb").read()).hexdigest(),
                "unityPoints": [[x, h - 1 - y] for x, y in POINTS],
                "rgba": samples})
    os.makedirs(os.path.dirname(args.out) or ".", exist_ok=True)
    tmp = args.out + ".tmp"
    with open(tmp, "w", encoding="utf-8") as fh:
        json.dump(out, fh, indent=1)
    os.replace(tmp, args.out)
    print("sampled %d lightmap PNGs -> %s" % (len(out["textures"]), args.out))
    return 0


if __name__ == "__main__":
    sys.exit(main())
