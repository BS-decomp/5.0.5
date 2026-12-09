#!/usr/bin/env python3
"""Compare the Unity GPU/CPU probe of the imported lightmaps with the PNG decode.

Inputs:
  exports/lightmap-samples.json  - Pillow decode of the PNG files
  exports/lightmap-probe.json    - written by client/.../LightmapProbe.cs
                                   (cpu: Texture2D.GetPixel, gpu: fragment shader
                                   sample, png: Unity's own PNG decoder)

Fails (exit 1) if any channel differs by more than 1/255 between the PNG file
and the value the fragment shader samples, or if the imported texture changed
size.

Output: exports/lightmap-decode-diff.json
"""

import argparse
import json
import os
import sys


def chunk(flat):
    return [flat[i:i + 4] for i in range(0, len(flat), 4)]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--samples", default="exports/lightmap-samples.json")
    ap.add_argument("--probe", default="exports/lightmap-probe.json")
    ap.add_argument("--out", default="exports/lightmap-decode-diff.json")
    ap.add_argument("--tolerance", type=int, default=1)
    args = ap.parse_args()

    samples = json.load(open(args.samples, encoding="utf-8"))
    probe = json.load(open(args.probe, encoding="utf-8"))
    by_path = {t["path"]: t for t in probe["entries"]}

    report = {"tolerance": args.tolerance, "textures": [], "failures": []}
    max_gpu = 0
    max_cpu = 0
    max_unity_png = 0
    for tex in samples["textures"]:
        path = tex["path"]
        pr = by_path.get(path)
        if pr is None:
            report["failures"].append("%s: not probed by the editor" % path)
            continue
        if (pr["width"], pr["height"]) != (tex["width"], tex["height"]):
            report["failures"].append("%s: size %dx%d != %dx%d" % (
                path, pr["width"], pr["height"], tex["width"], tex["height"]))
        gpu = chunk(pr["gpu"])
        cpu = chunk(pr["cpu"])
        unity_png = chunk(pr["png"])
        rec = {"path": path, "pillow": tex["rgba"], "cpu": cpu, "gpu": gpu,
               "unityPng": unity_png, "diffGpu": [], "diffCpu": [], "diffUnityPng": []}
        for i, ref in enumerate(tex["rgba"]):
            dg = max(abs(a - b) for a, b in zip(ref, gpu[i]))
            dc = max(abs(a - b) for a, b in zip(ref, cpu[i]))
            dp = max(abs(a - b) for a, b in zip(ref, unity_png[i]))
            rec["diffGpu"].append(dg)
            rec["diffCpu"].append(dc)
            rec["diffUnityPng"].append(dp)
            max_gpu = max(max_gpu, dg)
            max_cpu = max(max_cpu, dc)
            max_unity_png = max(max_unity_png, dp)
            if dg > args.tolerance:
                report["failures"].append(
                    "%s texel %s: pillow=%s gpu=%s diff=%d" % (
                        path, samples["points"][i], ref, gpu[i], dg))
            if dc > args.tolerance:
                report["failures"].append(
                    "%s texel %s: pillow=%s cpu=%s diff=%d" % (
                        path, samples["points"][i], ref, cpu[i], dc))
        report["textures"].append(rec)

    report["maxDiffGpu"] = max_gpu
    report["maxDiffCpu"] = max_cpu
    report["maxDiffUnityPng"] = max_unity_png
    report["ok"] = not report["failures"]
    os.makedirs(os.path.dirname(args.out) or ".", exist_ok=True)
    with open(args.out, "w", encoding="utf-8") as fh:
        json.dump(report, fh, indent=1)
    print("textures %d, max CPU diff %d, max GPU diff %d, Unity-PNG vs Pillow %d, failures %d" % (
        len(report["textures"]), max_cpu, max_gpu, max_unity_png,
        len(report["failures"])))
    for f in report["failures"][:20]:
        print("  !", f)
    return 0 if report["ok"] else 1


if __name__ == "__main__":
    sys.exit(main())
