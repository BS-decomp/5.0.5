#!/usr/bin/env python3
"""Rebind E5 geometry manifests after the scene files were renamed.

Paths are resolved from the exact serialized GameObject/Transform/MeshFilter/
MeshRenderer local IDs and object names in each manifest. The tool refuses
ambiguous or missing matches; it never guesses from the encrypted scene name.
Run without --apply to preview the mapping.
"""

import argparse
import glob
import json
import os
import re
import sys

DOC_RE = re.compile(r"\n--- !u!(\d+) &(\d+)\n")


def scene_index(path):
    with open(path, encoding="utf-8", errors="replace", newline="") as fh:
        text = fh.read()
    marks = list(DOC_RE.finditer(text))
    docs = {}
    for i, mark in enumerate(marks):
        end = marks[i + 1].start() if i + 1 < len(marks) else len(text)
        docs[(int(mark.group(1)), int(mark.group(2)))] = text[mark.end():end]
    return docs


def ref(doc, name):
    match = re.search(r"(?m)^  " + re.escape(name) + r": \{fileID: (-?\d+)", doc)
    return int(match.group(1)) if match else None


def name(doc):
    match = re.search(r"(?m)^  m_Name: (.*)$", doc)
    return match.group(1) if match else None


def scene_matches(docs, manifest):
    for record in manifest["renderers"]:
        go_id = record["gameObjectId"]
        go = docs.get((1, go_id), "")
        filter_doc = docs.get((33, record["filterId"]), "")
        renderer_doc = docs.get((23, record["rendererId"]), "")
        transform_doc = docs.get((4, record["transformId"]), "")
        if (name(go) != record["objectName"] or
                ref(filter_doc, "m_GameObject") != go_id or
                ref(renderer_doc, "m_GameObject") != go_id or
                ref(transform_doc, "m_GameObject") != go_id):
            return False
    return True


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--client", default="client")
    parser.add_argument("--manifests", default="tools/geometry")
    parser.add_argument("--apply", action="store_true",
                        help="write the unique scenePath values to manifests")
    args = parser.parse_args()

    client = os.path.abspath(args.client)
    scenes = {}
    for path in glob.glob(os.path.join(client, "Assets", "**", "*.unity"),
                          recursive=True):
        scenes[os.path.relpath(path, client).replace(os.sep, "/")] = scene_index(path)

    manifests = sorted(glob.glob(os.path.join(args.manifests, "level*.json")))
    if not manifests:
        parser.error("no level manifests found")
    assignments = {}
    errors = []
    for path in manifests:
        with open(path, encoding="utf-8") as fh:
            manifest = json.load(fh)
        matches = [scene_path for scene_path, docs in scenes.items()
                   if scene_matches(docs, manifest)]
        if len(matches) != 1:
            errors.append("%s: expected exactly one matching scene, found %d" %
                          (os.path.basename(path), len(matches)))
            continue
        scene_path = matches[0]
        if scene_path in assignments.values():
            errors.append("%s: scene assigned to multiple manifests: %s" %
                          (os.path.basename(path), scene_path))
            continue
        assignments[path] = scene_path

    if errors:
        for error in errors:
            print("FAIL " + error, file=sys.stderr)
        return 1

    for path, scene_path in assignments.items():
        with open(path, encoding="utf-8") as fh:
            manifest = json.load(fh)
        previous = manifest.get("scenePath")
        print("%s: %s -> %s" % (manifest["scene"], previous, scene_path))
        if args.apply and previous != scene_path:
            manifest["scenePath"] = scene_path
            with open(path, "w", encoding="utf-8", newline="\n") as fh:
                json.dump(manifest, fh, ensure_ascii=False, indent=1)
                fh.write("\n")
    print("TOTAL manifests=%d scenes=%d mode=%s" %
          (len(manifests), len(set(assignments.values())),
           "apply" if args.apply else "dry-run"))
    return 0


if __name__ == "__main__":
    sys.exit(main())
