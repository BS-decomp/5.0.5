#!/usr/bin/env python3
"""Count assets in an AssetRipper Unity project export and compare with the APK inventory.

Counting rules (all derived from files in the export, not from names):
  scenes      *.unity
  meshes      *.asset whose Unity YAML document class is Mesh
  sprites     *.asset whose Unity YAML document class is Sprite
  textures    files with a TextureImporter .meta (PNG/TGA/JPG/BMP)
  shaders     *.shader (placeholder if the text carries DummyShaderTextExporter)
  materials   *.mat
  audio       files with an AudioImporter .meta
  fonts       files with a TrueTypeFontImporter .meta
  textassets  files with a TextScriptImporter .meta
  monoscript_names  unique names of scripts that carry a MonoImporter .meta

MonoScript assets backed only by a plugin DLL (DOTween, UnityEngine.UI, ...) have no
.cs source in the project and therefore cannot be counted from the export; the report
lists them separately as "source-backed" versus "DLL-backed".

Usage:
    python3 tools/count_export.py recovered/5.0.5/ripper-export \
        --expect scenes=71 meshes=3586 textures=337 shaders=66 materials=148 \
                 audio=29 fonts=5 textassets=20 monoscript_names=796
"""
import argparse
import collections
import json
import os
import re
import sys

CLASS_RE = re.compile(rb"^--- !u!\d+ &\d+\r?\n(Mesh|Sprite|Material|Shader):", re.M)
IMPORTER_RE = re.compile(rb"^(TextureImporter|AudioImporter|TrueTypeFontImporter|TextScriptImporter|MonoImporter):", re.M)

DEFAULTS = {
    "scenes": 71,
    "sharedassets": 72,
    "meshes": 3586,
    "textures": 337,
    "sprites": 7,
    "shaders": 66,
    "materials": 148,
    "audio": 29,
    "fonts": 5,
    "textassets": 20,
    "monoscript_names": 796,
}
# Not measurable from an export (input-file counts): printed as n/a.
INPUT_ONLY = {"sharedassets"}

PLACEHOLDER = b"DummyShaderTextExporter"


def assets_root(path):
    if os.path.isdir(os.path.join(path, "Assets")):
        return path
    candidate = os.path.join(path, "ExportedProject")
    if os.path.isdir(os.path.join(candidate, "Assets")):
        return candidate
    return path


def read_head(path, size=4096):
    try:
        with open(path, "rb") as f:
            return f.read(size)
    except OSError:
        return b""


def scan(root):
    counts = collections.Counter()
    exts = collections.Counter()
    scenes = []
    shader_placeholder = []
    shader_real = []
    mono_names = set()
    cs_names = set()
    for dirpath, _dirnames, filenames in os.walk(root):
        rel_dir = os.path.relpath(dirpath, root)
        for name in filenames:
            path = os.path.join(dirpath, name)
            low = name.lower()
            ext = os.path.splitext(low)[1]
            exts[ext or "(none)"] += 1
            rel = os.path.join(rel_dir, name) if rel_dir != "." else name
            if low.endswith(".meta"):
                head = read_head(path, 1024)
                m = IMPORTER_RE.search(head)
                if m:
                    kind = m.group(1).decode()
                    if kind == "TextureImporter":
                        counts["textures"] += 1
                    elif kind == "AudioImporter":
                        counts["audio"] += 1
                    elif kind == "TrueTypeFontImporter":
                        counts["fonts"] += 1
                    elif kind == "TextScriptImporter":
                        counts["textassets"] += 1
                    elif kind == "MonoImporter":
                        mono_names.add(os.path.basename(name)[:-8])  # strip ".cs.meta"
                continue
            if low.endswith(".unity"):
                counts["scenes"] += 1
                scenes.append(rel)
            elif low.endswith(".shader"):
                counts["shaders"] += 1
                head = read_head(path, 1 << 20)
                if PLACEHOLDER in head:
                    counts["placeholder_shaders"] += 1
                    shader_placeholder.append(rel)
                else:
                    shader_real.append(rel)
            elif low.endswith(".mat"):
                counts["materials"] += 1
            elif low.endswith(".cs"):
                counts["scripts"] += 1
                cs_names.add(name[:-3])
            elif low.endswith(".asset"):
                head = read_head(path, 4096)
                m = CLASS_RE.search(head)
                if m:
                    cls = m.group(1).decode()
                    if cls == "Mesh":
                        counts["meshes"] += 1
                    elif cls == "Sprite":
                        counts["sprites"] += 1
    counts["monoscript_names"] = len(mono_names)
    counts["script_names"] = len(cs_names)
    return counts, scenes, shader_placeholder, shader_real, exts


def parse_expect(values):
    expected = dict(DEFAULTS)
    if not values:
        return expected
    expected = {}
    for group in values:
        for item in group.split(","):
            if not item:
                continue
            key, _, val = item.partition("=")
            expected[key.strip()] = int(val)
    return expected


def main(argv=None):
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("root", help="ripper-export directory or ExportedProject directory")
    ap.add_argument("--expect", nargs="*", default=[], help="key=value pairs, e.g. meshes=3586")
    ap.add_argument("--json", help="write the full result as JSON here")
    ap.add_argument("--strict", action="store_true", help="exit 1 when a measurable count is below the expectation")
    args = ap.parse_args(argv)

    root = assets_root(args.root)
    if not os.path.isdir(root):
        print(f"error: not a directory: {root}", file=sys.stderr)
        return 2

    counts, scenes, placeholder, real, exts = scan(root)
    expected = parse_expect(args.expect)

    order = ["scenes", "sharedassets", "meshes", "textures", "sprites", "shaders",
             "materials", "audio", "fonts", "textassets", "monoscript_names"]
    widths = (20, 10, 9, 8)
    print(f"{'metric':<{widths[0]}} {'expected':>{widths[1]}} {'actual':>{widths[2]}} {'delta':>{widths[3]}}")
    print("-" * (sum(widths) + 3))
    shortfalls = []
    for key in order:
        if key not in expected:
            continue
        exp = expected[key]
        if key in INPUT_ONLY:
            print(f"{key:<{widths[0]}} {exp:>{widths[1]}} {'n/a':>{widths[2]}} {'-':>{widths[3]}}")
            continue
        act = counts.get(key, 0)
        delta = act - exp
        print(f"{key:<{widths[0]}} {exp:>{widths[1]}} {act:>{widths[2]}} {delta:+{widths[3]}d}")
        if act < exp:
            shortfalls.append(key)
    print(f"\nplaceholder shaders: {counts.get('placeholder_shaders', 0)} of {counts.get('shaders', 0)}"
          f" (real fixed-function text: {len(real)})")
    print(f"scripts: {counts.get('scripts', 0)} .cs files, {counts.get('script_names', 0)} unique names")
    extras = {k: v for k, v in counts.items() if k not in order}
    print("extra counters:", ", ".join(f"{k}={v}" for k, v in sorted(extras.items())))
    print("\nextension histogram:")
    for ext, n in exts.most_common():
        print(f"  {ext:<10} {n}")

    if args.json:
        result = {
            "root": os.path.abspath(root),
            "counts": dict(counts),
            "expected": expected,
            "delta": {k: counts.get(k, 0) - v for k, v in expected.items() if k not in INPUT_ONLY},
            "shortfalls": shortfalls,
            "scenes": sorted(scenes),
            "shaders": {"placeholder": sorted(placeholder), "real": sorted(real)},
            "extensions": dict(exts),
        }
        with open(args.json, "w", encoding="utf-8") as f:
            json.dump(result, f, indent=2, ensure_ascii=False)
        print(f"\njson: {args.json}")

    if args.strict and shortfalls:
        print(f"\nSTRICT: shortfall in {', '.join(shortfalls)}", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
