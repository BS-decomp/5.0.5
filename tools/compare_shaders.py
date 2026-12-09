#!/usr/bin/env python3
"""Compare shaders extracted from the APK against the shaders in the recovered project.

Ground truth: tools/shader-extract/inventory.json + shader_NN_*.txt (written by
tools/extract_shader_texts.py from the serialized Shader objects of the 5.0.5 APK).
Target: client/Assets/**/*.shader (read-only here).

What is compared: declared shader name, the ordered property list (name, display name,
type, default, texture options), per-subshader LOD and tags, per-pass render state and
the SetTexture chain. Compiled GLSL is not compared: it is evidence, not source.

Status per shader:
  match       project shader equals the APK evidence
  placeholder the project shader is AssetRipper's DummyShaderTextExporter stub
  drift       the project shader exists but differs from the APK evidence
  builtin     engine built-in shader; Unity 2021.3 supplies it, no project file expected
  missing     neither in the project nor excused as a built-in

Modes:
  --audit   (default) non-zero only on missing/drift; placeholders are reported
  --gate    acceptance gate: non-zero if any placeholder, drift or missing remains

Usage:
  python3 tools/compare_shaders.py --inventory tools/shader-extract/inventory.json \
      --client client/Assets --json exports/shader-compare.json [--gate]
"""

import argparse
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from extract_shader_texts import parse_shader, compare_parsed  # noqa: E402

BUILTIN_CATEGORIES = ('unity default_resources', 'unity_builtin_extra')
STUB_MARKER = 'DummyShaderTextExporter'


def project_shaders(client_assets):
    """Index project .shader files by file name and by the name declared inside."""
    by_file = {}
    by_declared = {}
    for dirpath, _d, filenames in os.walk(client_assets):
        for fn in filenames:
            if not fn.endswith('.shader'):
                continue
            path = os.path.join(dirpath, fn)
            by_file.setdefault(os.path.splitext(fn)[0], path)
            head = open(path, encoding='utf-8', errors='replace').read(4096)
            m = re.search(r'Shader\s+"([^"]+)"', head)
            if m:
                by_declared.setdefault(m.group(1), path)
    return by_file, by_declared


def _declared_of(path):
    head = open(path, encoding='utf-8', errors='replace').read(4096)
    m = re.search(r'Shader\s+"([^"]+)"', head)
    return m.group(1) if m else None


def main(argv=None):
    ap = argparse.ArgumentParser()
    ap.add_argument('--inventory', default='tools/shader-extract/inventory.json')
    ap.add_argument('--extract-dir', default=None,
                    help='directory with the .txt/.meta.json files (default: next to inventory)')
    ap.add_argument('--client', default='client/Assets')
    ap.add_argument('--json', default='exports/shader-compare.json')
    ap.add_argument('--gate', action='store_true')
    ap.add_argument('--no-inventory', action='store_true',
                    help='do not write project status back into the extraction inventory')
    ap.add_argument('--quiet', action='store_true')
    args = ap.parse_args(argv)

    extract_dir = args.extract_dir or os.path.dirname(os.path.abspath(args.inventory))
    inv = json.load(open(args.inventory, encoding='utf-8'))
    by_file, by_declared = project_shaders(args.client)
    files = by_file

    rows = []
    counts = dict(match=0, placeholder=0, drift=0, builtin=0, missing=0)
    unexpected = []
    for entry in inv['shaders']:
        name = entry['name']
        meta_path = os.path.join(extract_dir, os.path.basename(entry['file']).replace('.txt', '.meta.json'))
        meta = json.load(open(meta_path, encoding='utf-8'))
        txt_path = os.path.join(extract_dir, entry['file'])
        apk_text = open(txt_path, encoding='latin-1').read()
        apk = parse_shader(apk_text)

        declared = entry.get('declaredName')
        path = by_file.get(name) or (by_declared.get(declared) if declared else None)
        row = dict(index=entry['index'], name=name, declaredName=entry['declaredName'],
                   category=entry['category'], file=entry['file'],
                   hasCompiledPrograms=entry['hasCompiledPrograms'],
                   properties=len(apk['properties']),
                   passes=entry['passes'], projectFile=None, status=None, drift=[])
        if path is None:
            if entry['category'] in BUILTIN_CATEGORIES:
                row['status'] = 'builtin'
            else:
                row['status'] = 'missing'
                unexpected.append((name, 'no project file and not a built-in'))
        else:
            row['projectFile'] = os.path.relpath(path)
            text = open(path, encoding='utf-8', errors='replace').read()
            if STUB_MARKER in text:
                row['status'] = 'placeholder'
                parsed = parse_shader(text)
                row['drift'] = compare_parsed(apk, parsed)
                row['projectProperties'] = len(parsed['properties'])
            else:
                parsed = parse_shader(text)
                drift = compare_parsed(apk, parsed)
                row['drift'] = drift
                row['projectProperties'] = len(parsed['properties'])
                if drift:
                    row['status'] = 'drift'
                    unexpected.append((name, '%d drift lines' % len(drift)))
                else:
                    row['status'] = 'match'
        counts[row['status']] += 1
        rows.append(row)

    # every .shader file in the project must be accounted for
    all_paths = {os.path.abspath(p) for p in by_file.values()}
    matched_paths = {os.path.abspath(r['projectFile']) for r in rows if r['projectFile']}
    orphans = sorted(os.path.splitext(os.path.basename(p))[0]
                     for p in all_paths - matched_paths)

    result = dict(inventory=os.path.abspath(args.inventory), client=os.path.abspath(args.client),
                  total=len(rows), counts=counts,
                  stub_marker=STUB_MARKER,
                  placeholder_equals_compiled_programs=None,
                  projectFiles=len(files), orphanProjectShaders=orphans, shaders=rows)

    # independent cross-check: does "AssetRipper stubbed it" line up with
    # "the shader has compiled programs in the APK"?
    # only meaningful while stubs exist: "AssetRipper stubbed it" must line up with
    # "the shader had compiled programs in the APK". Once the stubs are rebuilt the
    # question no longer has a subject, so the field is n/a instead of a false.
    pairs = [(r['hasCompiledPrograms'], r['status'] == 'placeholder')
             for r in rows if r['status'] in ('placeholder', 'match')]
    result['placeholder_equals_compiled_programs'] = (
        all(a == b for a, b in pairs) if counts['placeholder'] else None)

    if not args.no_inventory:
        # the inventory is the single place that answers "what do we do with shader N"
        for entry, row in zip(inv['shaders'], rows):
            entry['projectStatus'] = row['status']
            entry['projectFile'] = row['projectFile']
            entry['projectDriftLines'] = len(row['drift'])
        inv['groups'] = dict(
            text_intact=counts['match'],
            ripper_placeholder=counts['placeholder'],
            needs_rebuild=counts['placeholder'] + counts['drift'],
            builtin=counts['builtin'],
            missing=counts['missing'],
            note='text_intact = project text equals the APK evidence; '
                 'ripper_placeholder = AssetRipper wrote DummyShaderTextExporter; '
                 'builtin = engine built-in, Unity 2021 supplies it')
        inv['compare'] = dict(json=os.path.abspath(args.json), total=len(rows),
                              counts=counts, orphans=orphans)
        with open(args.inventory, 'w', encoding='utf-8') as fh:
            json.dump(inv, fh, indent=1, ensure_ascii=False)
            fh.write('\n')

    os.makedirs(os.path.dirname(os.path.abspath(args.json)), exist_ok=True)
    with open(args.json, 'w', encoding='utf-8') as fh:
        json.dump(result, fh, indent=1, ensure_ascii=False)
        fh.write('\n')

    if not args.quiet:
        print('%-4s %-48s %-24s %-12s %-3s %s'
              % ('#', 'asset name', 'category', 'status', 'pr', 'project file'))
        for r in rows:
            print('%-4d %-48s %-24s %-12s %-3d %s'
                  % (r['index'], r['name'][:48], r['category'], r['status'],
                     r['properties'], r['projectFile'] or '-'))
        print()
        print('total %d | match %d | placeholder %d | drift %d | builtin %d | missing %d'
              % (len(rows), counts['match'], counts['placeholder'], counts['drift'],
                 counts['builtin'], counts['missing']))
        print('project .shader files: %d, orphan (not in APK inventory): %d'
              % (len(set(by_file.values())), len(orphans)))
        if orphans:
            print('  ' + ', '.join(orphans))
        print('placeholder == hasCompiledPrograms: %s'
              % ('n/a (no placeholders left)'
                 if result['placeholder_equals_compiled_programs'] is None
                 else result['placeholder_equals_compiled_programs']))
        for name, why in unexpected:
            print('UNEXPECTED %s: %s' % (name, why))

    if args.gate:
        ok = (counts['placeholder'] == 0 and counts['drift'] == 0
              and counts['missing'] == 0 and not orphans)
        print('gate: %s' % ('PASS' if ok else 'FAIL'))
        return 0 if ok else 1
    if counts['missing'] or counts['drift'] or orphans:
        return 1
    return 0


if __name__ == '__main__':
    sys.exit(main())
