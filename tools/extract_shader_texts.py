#!/usr/bin/env python3
"""Extract original shader source text from Unity 4.7.2f1 serialized Shader objects.

Why this exists: AssetRipper 2.0.0 exports Unity 4 shaders as DummyShaderTextExporter
stubs for everything it cannot translate (38 of 44 project shaders here). Unity 4.7
serializes the *whole* .shader text (Properties, SubShader/Pass state and the compiled
GLES/GLES3 programs) inside the Shader object, so the original text is in the APK and
can be recovered without guessing.

Serialized file format (verified against every file in assets/bin/Data):
  header   big-endian: metadataSize u32, fileSize u32, version u32 (=9), dataOffset u32,
           endianness u8 (0 = little-endian metadata), 3 reserved bytes
  metadata little-endian: unityVersion (NUL-terminated, align 4), targetPlatform i32,
           enableTypeTree u8 (+3 pad), typeCount i32, objectCount i32,
           then objectCount entries of 20 bytes:
             pathID i32, byteStart u32, byteSize u32, typeID i32, classID i32
           (typeID is -N for script types, classID is the stable Unity class id)
  data     at dataOffset + byteStart

Type trees are stripped (typeCount = 0), so objects are read by class id and by the
documented layout of the Shader class, not by reflection over a type tree:

  Shader (class id 48):
    string assetName      u32 len + bytes + NUL, aligned to 4
    string script         u32 len + bytes + NUL, aligned to 4   <- original .shader text
    blob   propState      small trailing blob (recorded as hex, not interpreted)

Usage:
  extract_shader_texts.py --data <Data dir> --out tools/shader-extract
  extract_shader_texts.py --data <Data dir> --out <dir> --selfcheck <exportedproject dir>
"""

import argparse
import hashlib
import json
import os
import re
import struct
import sys

CLASS_SHADER = 48

# --------------------------------------------------------------------------- container


class SerializedFile:
    def __init__(self, path):
        self.path = path
        with open(path, 'rb') as fh:
            self.data = fh.read()
        d = self.data
        if len(d) < 20:
            raise ValueError('%s: too small for a serialized file' % path)
        meta_size, file_size, version, data_offset = struct.unpack('>IIII', d[:16])
        if version != 9:
            raise ValueError('%s: serialized version %d, expected 9' % (path, version))
        if len(d) != file_size:
            raise ValueError('%s: file size %d, header says %d' % (path, len(d), file_size))
        self.meta_size = meta_size
        self.version = version
        self.data_offset = data_offset
        self.endian_byte = d[16]
        if self.endian_byte != 0:
            raise ValueError('%s: endianness byte %d, only little-endian metadata handled'
                             % (path, self.endian_byte))
        p = 20
        e = d.index(b'\x00', p)
        self.unity_version = d[p:e].decode('ascii', 'replace')
        p = (e + 1 + 3) // 4 * 4
        self.platform = struct.unpack('<i', d[p:p + 4])[0]
        p += 4
        self.type_tree_enabled = d[p] != 0
        p += 4                      # bool + align
        self.type_count = struct.unpack('<i', d[p:p + 4])[0]
        p += 4
        self.object_count = struct.unpack('<i', d[p:p + 4])[0]
        p += 4
        self.objects = []
        for _ in range(self.object_count):
            pid, start, size, typed, classid = struct.unpack('<iiiii', d[p:p + 20])
            p += 20
            self.objects.append(dict(path_id=pid, byte_start=start, byte_size=size,
                                     type_id=typed, class_id=classid))

    def blob(self, obj):
        a = self.data_offset + obj['byte_start']
        return self.data[a:a + obj['byte_size']]

    def file_name(self):
        return os.path.basename(self.path)


def _read_string(buf, p):
    n = struct.unpack('<I', buf[p:p + 4])[0]
    p += 4
    if n > 1 << 24:
        raise ValueError('implausible string length %d at %d' % (n, p - 4))
    s = buf[p:p + n]
    p += n
    if p < len(buf) and buf[p] == 0:
        p += 1
    return s, (p + 3) // 4 * 4


def read_shader_object(sf, obj):
    """Return dict(name, script, tail) for one Shader object, validating the layout."""
    buf = sf.blob(obj)
    name, p = _read_string(buf, 0)
    script, p = _read_string(buf, p)
    tail = buf[p:]
    return dict(name=name.decode('utf-8', 'replace'),
                script=script, tail=tail)


# --------------------------------------------------------------------------- shader text
#
# The recovered text is Unity's normalised serialization of the original .shader file:
# one statement per line, no indentation semantics, compiled programs inlined as
#   Program "vp" { SubProgram "gles " { "!!GLES\n..." } ... }
# Parsing it the same way for the APK text and for a project .shader file is what makes
# a byte-honest comparison possible.

_STATE_KEYS = ('ZWrite', 'ZTest', 'Cull', 'ZClip', 'Blend', 'BlendOp', 'ColorMask',
               'Offset', 'AlphaTest', 'Lighting', 'Material', 'SeparateSpecular',
               'ColorMaterial', 'Fog', 'Name', 'Tags', 'BindChannels', 'SetTexture',
               'Stencil')


def strip_comments(text):
    out = []
    i = 0
    n = len(text)
    while i < n:
        c = text[i]
        if c == '"':
            j = i + 1
            while j < n:
                if text[j] == '\\':
                    j += 2
                    continue
                if text[j] == '"':
                    j += 1
                    break
                j += 1
            out.append(text[i:j])
            i = j
        elif text.startswith('//', i):
            j = text.find('\n', i)
            i = n if j < 0 else j
        elif text.startswith('/*', i):
            j = text.find('*/', i + 2)
            i = n if j < 0 else j + 2
        else:
            out.append(c)
            i += 1
    return ''.join(out)


def _match_block(text, i):
    """text[i] == '{'; return (content, index_after_closing_brace)."""
    assert text[i] == '{'
    depth = 0
    j = i
    n = len(text)
    while j < n:
        c = text[j]
        if c == '"':
            j += 1
            while j < n:
                if text[j] == '\\':
                    j += 2
                    continue
                if text[j] == '"':
                    break
                j += 1
            j += 1
            continue
        if c == '{':
            depth += 1
        elif c == '}':
            depth -= 1
            if depth == 0:
                return text[i + 1:j], j + 1
        j += 1
    raise ValueError('unbalanced block')


def _match_bracket(text, i, open_ch, close_ch):
    depth = 0
    j = i
    n = len(text)
    while j < n:
        c = text[j]
        if c == '"':
            j += 1
            while j < n:
                if text[j] == '\\':
                    j += 2
                    continue
                if text[j] == '"':
                    break
                j += 1
        elif c == open_ch:
            depth += 1
        elif c == close_ch:
            depth -= 1
            if depth == 0:
                return text[i + 1:j], j + 1
        j += 1
    raise ValueError('unbalanced %s%s' % (open_ch, close_ch))


def _clean(s):
    return re.sub(r'\s+', ' ', s).strip()


def parse_properties(body):
    """Parse the inside of a Properties { } block into ordered entries."""
    props = []
    i = 0
    n = len(body)
    while i < n:
        while i < n and body[i].isspace():
            i += 1
        if i >= n:
            break
        m = re.match(r'[^\s(]*', body[i:])
        name = m.group(0)
        i += len(name)
        while i < n and body[i].isspace():
            i += 1
        paren = None
        if i < n and body[i] == '(':
            paren, i = _match_bracket(body, i, '(', ')')
        default = None
        options = None
        j = i
        while j < n and body[j].isspace():
            j += 1
        if j < n and body[j] == '=':
            j += 1
            while j < n and body[j].isspace():
                j += 1
            if j < n and body[j] == '"':
                k = j + 1
                while k < n:
                    if body[k] == '\\':
                        k += 2
                        continue
                    if body[k] == '"':
                        break
                    k += 1
                default = body[j:k + 1]
                j = k + 1
            elif j < n and body[j] == '(':
                default, j = _match_bracket(body, j, '(', ')')
                default = '(' + default + ')'
            else:
                m = re.match(r'[^\s{]*', body[j:])
                default = m.group(0)
                j += len(default)
            i = j
        while i < n and body[i].isspace():
            i += 1
        if i < n and body[i] == '{':
            options, i = _match_block(body, i)
            options = _clean(options)
        display = None
        typ = None
        if paren is not None:
            parts = _split_top(paren)
            if len(parts) >= 2:
                display = parts[0].strip()
                typ = parts[1].strip()
            elif len(parts) == 1:
                typ = parts[0].strip()
        props.append(dict(name=name, display=display, type=typ,
                          default=default, options=options))
    return props


def _split_top(s):
    out = []
    depth = 0
    cur = []
    i = 0
    n = len(s)
    while i < n:
        c = s[i]
        if c == '"':
            j = i + 1
            while j < n:
                if s[j] == '\\':
                    j += 2
                    continue
                if s[j] == '"':
                    break
                j += 1
            cur.append(s[i:j + 1])
            i = j + 1
            continue
        if c in '([':
            depth += 1
        elif c in ')]':
            depth -= 1
        if c == ',' and depth == 0:
            out.append(''.join(cur))
            cur = []
        else:
            cur.append(c)
        i += 1
    out.append(''.join(cur))
    return out


def _parse_bind_channels(body):
    binds = []
    for line in _clean(body).split('\n'):
        for m in re.finditer(r'Bind\s+"([^"]+)"\s*,\s*([A-Za-z]+)', body):
            binds.append('%s=%s' % (m.group(1), m.group(2)))
    return binds


def _parse_tags(body):
    tags = {}
    for m in re.finditer(r'"([^"]+)"\s*=\s*"([^"]*)"', body):
        tags[m.group(1)] = m.group(2)
    return tags


def _parse_programs(body):
    """Return list of {profile: [block, ...]} for Program "vp"/"fp"."""
    progs = []
    i = 0
    n = len(body)
    body = strip_comments(body)
    while i < n:
        m = re.match(r'\s*SubProgram\s+"([^"]*)"\s*', body[i:])
        if not m:
            break
        i += m.end()
        if i < n and body[i] == '{':
            inner, i = _match_block(body, i)
            code = None
            q = inner.find('"')
            if q >= 0:
                j = q + 1
                while j < len(inner):
                    if inner[j] == '\\':
                        j += 2
                        continue
                    if inner[j] == '"':
                        break
                    j += 1
                code = inner[q + 1:j]
            progs.append(dict(profile=m.group(1).strip(), code=code,
                              code_len=len(code) if code else 0))
    return progs


def parse_pass(body):
    body = strip_comments(body)
    state = {}
    settextures = []
    programs = []
    i = 0
    n = len(body)
    while i < n:
        c = body[i]
        if c.isspace():
            i += 1
            continue
        m = re.match(r'[A-Za-z_][A-Za-z0-9_]*', body[i:])
        if not m:
            i += 1
            continue
        key = m.group(0)
        i += m.end()
        if key == 'Program':
            j = i
            while j < n and body[j].isspace():
                j += 1
            pm = re.match(r'"([^"]*)"', body[j:])
            if pm:
                j += pm.end()
            while j < n and body[j].isspace():
                j += 1
            if j < n and body[j] == '{':
                inner, j = _match_block(body, j)
                programs.append(dict(kind=pm.group(1) if pm else '?',
                                     subprograms=_parse_programs(inner)))
            i = j
            continue
        if key == 'SetTexture':
            j = i
            while j < n and body[j].isspace():
                j += 1
            slot = None
            if j < n and body[j] == '[':
                slot, j = _match_bracket(body, j, '[', ']')
            while j < n and body[j].isspace():
                j += 1
            cmds = []
            if j < n and body[j] == '{':
                inner, j = _match_block(body, j)
                for cm in re.finditer(r'(combine|Matrix|constantColor)\s+[^\n}]*', _clean(inner)):
                    cmds.append(_clean(cm.group(0)))
            settextures.append(dict(slot=slot, commands=cmds))
            i = j
            continue
        if key == 'Tags':
            j = i
            while j < n and body[j].isspace():
                j += 1
            if j < n and body[j] == '{':
                inner, j = _match_block(body, j)
                state['Tags'] = _parse_tags(inner)
            i = j
            continue
        if key == 'BindChannels':
            j = i
            while j < n and body[j].isspace():
                j += 1
            if j < n and body[j] == '{':
                inner, j = _match_block(body, j)
                state['BindChannels'] = _parse_bind_channels(inner)
            i = j
            continue
        if key == 'Fog':
            j = i
            while j < n and body[j].isspace():
                j += 1
            if j < n and body[j] == '{':
                inner, j = _match_block(body, j)
                state['Fog'] = _clean(inner)
                i = j
                continue
        # plain state statement: consume to end of line / closing brace / comment
        j = i
        while j < n and body[j] not in '{\n}':
            j += 1
        arg = _clean(body[i:j])
        if key in _STATE_KEYS or True:
            if key in state:
                state[key] = state[key] + ' | ' + arg
            else:
                state[key] = arg
        i = j
    return dict(state=state, setTextures=settextures, programs=programs)


_CODE_BLOCK_RE = re.compile(
    r"\b(CGPROGRAM|CGINCLUDE|HLSLPROGRAM|HLSLINCLUDE|GLSLPROGRAM|GLSLINCLUDE)\b")
_CODE_BLOCK_END = dict(CGPROGRAM="ENDCG", CGINCLUDE="ENDCG",
                       HLSLPROGRAM="ENDHLSL", HLSLINCLUDE="ENDHLSL",
                       GLSLPROGRAM="ENDGLSL", GLSLINCLUDE="ENDGLSL")


def strip_code_blocks(text):
    """Remove shader program bodies (CGPROGRAM .. ENDCG and friends).

    A rebuilt .shader carries real code inside its passes; that code is not part of
    the comparable surface (name, properties, subshader/pass state, SetTexture), and
    without this the token walker reads every code line as a render-state key.
    Extracted APK text has no code blocks, so this is a no-op for the evidence side.
    """
    out = []
    i = 0
    while True:
        m = _CODE_BLOCK_RE.search(text, i)
        if not m:
            out.append(text[i:])
            break
        out.append(text[i:m.start()])
        end = _CODE_BLOCK_END[m.group(1)]
        j = text.find(end, m.end())
        if j < 0:
            out.append(text[m.start():])
            break
        out.append("\n")
        i = j + len(end)
    return "".join(out)


def parse_shader(text):
    """Parse normalised shader source into a comparable structure."""
    src = strip_code_blocks(strip_comments(text))
    out = dict(name=None, properties=[], subshaders=[], fallback=None,
               customEditor=None, category=None)
    i = 0
    n = len(src)
    while i < n:
        c = src[i]
        if c.isspace():
            i += 1
            continue
        m = re.match(r'[A-Za-z_][A-Za-z0-9_]*', src[i:])
        if not m:
            i += 1
            continue
        key = m.group(0)
        i += m.end()
        j = i
        while j < n and src[j].isspace():
            j += 1
        if key == 'Shader':
            if j < n and src[j] == '"':
                k = src.index('"', j + 1)
                out['name'] = src[j + 1:k]
                j = k + 1
            while j < n and src[j].isspace():
                j += 1
            if j < n and src[j] == '{':
                body, i = _match_block(src, j)
                _parse_shader_body(body, out)
            continue
        if key in ('Properties',):
            if j < n and src[j] == '{':
                body, i = _match_block(src, j)
                out['properties'] = parse_properties(body)
            continue
        if key in ('Fallback', 'CustomEditor', 'Dependency'):
            if j < n and src[j] == '"':
                k = src.index('"', j + 1)
                out['fallback' if key == 'Fallback' else 'customEditor'] = src[j + 1:k]
                i = k + 1
            continue
        i = j
        # skip unknown statement tokens
        while i < n and src[i] not in '\n{}':
            i += 1
    return out


def _parse_shader_body(body, out):
    i = 0
    n = len(body)
    while i < n:
        c = body[i]
        if c.isspace():
            i += 1
            continue
        m = re.match(r'[A-Za-z_][A-Za-z0-9_]*', body[i:])
        if not m:
            i += 1
            continue
        key = m.group(0)
        i += m.end()
        j = i
        while j < n and body[j].isspace():
            j += 1
        if key in ('SubShader', 'Category'):
            if j < n and body[j] == '{':
                inner, i = _match_block(body, j)
                if key == 'SubShader':
                    out['subshaders'].append(_parse_subshader(inner))
                else:
                    _parse_shader_body(inner, out)
                    out['category'] = True
                continue
        if key == 'Properties':
            if j < n and body[j] == '{':
                inner, i = _match_block(body, j)
                out['properties'] = parse_properties(inner)
            continue
        if key == 'Fallback':
            if j < n and body[j] == '"':
                k = body.index('"', j + 1)
                out['fallback'] = body[j + 1:k]
                i = k + 1
            continue
        if key == 'LOD':
            jj = j
            while jj < n and body[jj] not in '\n}':
                jj += 1
            out['lod'] = _clean(body[j:jj])
            i = jj
            continue
        if key == 'Tags':
            if j < n and body[j] == '{':
                inner, i = _match_block(body, j)
                out['tags'] = _parse_tags(inner)
            continue
        # unknown: skip token
        i = j
        while i < n and body[i] not in '\n{}':
            i += 1
    return out


def _parse_subshader(body):
    sub = dict(lod=None, tags={}, passes=[])
    i = 0
    n = len(body)
    while i < n:
        c = body[i]
        if c.isspace():
            i += 1
            continue
        m = re.match(r'[A-Za-z_][A-Za-z0-9_]*', body[i:])
        if not m:
            i += 1
            continue
        key = m.group(0)
        i += m.end()
        j = i
        while j < n and body[j].isspace():
            j += 1
        if key == 'Pass':
            if j < n and body[j] == '{':
                inner, i = _match_block(body, j)
                sub['passes'].append(parse_pass(inner))
            continue
        if key == 'Tags':
            if j < n and body[j] == '{':
                inner, i = _match_block(body, j)
                sub['tags'] = _parse_tags(inner)
            continue
        if key == 'LOD':
            jj = j
            while jj < n and body[jj] not in '\n}':
                jj += 1
            sub['lod'] = _clean(body[j:jj])
            i = jj
            continue
        i = j
        while i < n and body[i] not in '\n{}':
            i += 1
    return sub


# --------------------------------------------------------------------------- extraction

PRINTABLE = re.compile(rb'^[\x09\x0a\x0d\x20-\x7e]*$')


def validate_script(script, where):
    """Sanity gates from the plan: marker, length prefix, printable ASCII, SubShader."""
    problems = []
    if not script:
        problems.append('empty')
        return problems
    if not script.lstrip().startswith(b'Shader "'):
        problems.append('no `Shader "` marker')
    if b'SubShader' not in script:
        problems.append('no SubShader')
    if not PRINTABLE.match(script):
        problems.append('non-printable bytes')
    return problems


def category_of(path, data_root):
    rel = os.path.relpath(path, data_root)
    if rel.startswith('Resources' + os.sep) or rel.split(os.sep)[0] == 'Resources':
        return 'unity_builtin_extra'
    if os.path.basename(path) == 'unity default resources':
        return 'unity default_resources'
    if os.path.basename(path).endswith('.assets'):
        return 'project_sharedassets'
    return 'project_bundle'


def collect(data_root):
    entries = []
    for dirpath, _dirnames, filenames in os.walk(data_root):
        for fn in sorted(filenames):
            if fn.endswith(('.resS', '.xml', '.png')):
                continue
            path = os.path.join(dirpath, fn)
            if os.sep + 'Managed' + os.sep in path or os.sep + 'MonoBleedingEdge' + os.sep in path:
                continue
            if fn.endswith(('.dll', '.enc', '.so', '.mdb', '.pdb')):
                continue
            try:
                sf = SerializedFile(path)
            except Exception as exc:               # not a serialized file
                print('  skip %s: %s' % (fn, exc))
                continue
            for obj in sf.objects:
                if obj['class_id'] != CLASS_SHADER:
                    continue
                sh = read_shader_object(sf, obj)
                entries.append(dict(sf=sf, obj=obj, name=sh['name'],
                                    script=sh['script'], tail=sh['tail'],
                                    category=category_of(path, data_root)))
    # stable order: project shaders by asset name, then built-ins
    rank = {'project_sharedassets': 0, 'project_bundle': 0,
            'unity default_resources': 1, 'unity_builtin_extra': 2}
    entries.sort(key=lambda e: (rank[e['category']], e['name'].lower(),
                                e['sf'].file_name(), e['obj']['path_id']))
    return entries


def classify_family(asset_name, declared, category):
    """Name the shader family from evidence in the extracted object, for the rebuild plan.

    Never guessed from the file name alone: the decision uses the declared shader name
    (which is inside the recovered text) and the container it came from.
    """
    d = declared or ''
    if category == 'unity default_resources':
        return 'unity-builtin:default-resources'
    if category == 'unity_builtin_extra':
        return 'unity-builtin:builtin-extra'
    if d.startswith('ProBuilder/') or d.startswith('Hidden/ProBuilder/'):
        return 'probuilder'
    if d.startswith('MADFINGER/'):
        return 'madfinger'
    if d.startswith('WFX/'):
        return 'wfx'
    if d.startswith('Mobile/'):
        return 'unity47-mobile'
    if asset_name == 'Unlit-Alpha' and d == 'Unlit/Transparent':
        return 'unity47-unlit-alpha'
    if d.startswith('Unlit/') or d.startswith('Hidden/Unlit/'):
        return 'ngui-unlit'
    return 'custom'


def safe_name(name, fallback):
    s = name if name else fallback
    s = s.strip().replace(' ', '_')
    s = re.sub(r'[^A-Za-z0-9._+-]', '-', s)
    s = re.sub(r'-+', '-', s).strip('-_')
    return s or fallback


def main(argv=None):
    ap = argparse.ArgumentParser()
    ap.add_argument('--data', required=True, help='assets/bin/Data directory of the APK')
    ap.add_argument('--out', required=True, help='output directory (tools/shader-extract)')
    ap.add_argument('--selfcheck', help='ExportedProject/Assets dir with known-real .shader '
                                       'files; compare property-by-property and exit !=0 on drift')
    ap.add_argument('--limit', type=int, default=0)
    args = ap.parse_args(argv)

    entries = collect(args.data)
    if args.limit:
        entries = entries[:args.limit]
    os.makedirs(args.out, exist_ok=True)

    inventory = []
    problems_total = 0
    for idx, e in enumerate(entries, 1):
        where = '%s:pathID %d' % (e['sf'].file_name(), e['obj']['path_id'])
        problems = validate_script(e['script'], where)
        text = e['script'].decode('latin-1')
        parsed = parse_shader(text)
        declared = parsed['name']
        name_for_file = safe_name(e['name'] or declared or '', 'shader')
        base = 'shader_%02d_%s' % (idx, name_for_file)
        txt_path = os.path.join(args.out, base + '.txt')
        with open(txt_path, 'wb') as fh:
            fh.write(e['script'])
        compiled = any(any(sp['code'] for pr in p['programs'] for sp in pr['subprograms'])
                       for s in parsed['subshaders'] for p in s['passes'])
        profiles = sorted({sp['profile'] for s in parsed['subshaders']
                           for p in s['passes'] for pr in p['programs']
                           for sp in pr['subprograms'] if sp['code']})
        family = classify_family(e['name'], declared, e['category'])
        meta = dict(
            name=e['name'],
            family=family,
            declaredName=declared,
            file=base + '.txt',
            source='apk',
            sourceFile=e['sf'].file_name(),
            pathID=e['obj']['path_id'],
            category=e['category'],
            sha256=hashlib.sha256(e['script']).hexdigest(),
            byteSize=len(e['script']),
            properties=parsed['properties'],
            passState=[dict(lod=s['lod'], tags=s['tags'], passes=[
                dict(state=p['state'], setTextures=p['setTextures'])
                for p in s['passes']]) for s in parsed['subshaders']],
            fallback=parsed.get('fallback'),
            hasCompiledPrograms=compiled,
            compiledProfiles=profiles,
            trailingBlob=e['tail'].hex(),
            problems=problems,
        )
        with open(os.path.join(args.out, base + '.meta.json'), 'w') as fh:
            json.dump(meta, fh, indent=1, ensure_ascii=False)
            fh.write('\n')
        problems_total += len(problems)
        inventory.append(dict(index=idx, name=e['name'], declaredName=declared,
                              family=family, category=e['category'], file=base + '.txt',
                              properties=len(parsed['properties']),
                              subshaders=len(parsed['subshaders']),
                              passes=sum(len(s['passes']) for s in parsed['subshaders']),
                              hasCompiledPrograms=compiled,
                              byteSize=len(e['script']),
                              sha256=meta['sha256'],
                              problems=problems))

    with open(os.path.join(args.out, 'inventory.json'), 'w') as fh:
        json.dump(dict(source='apk', apkUnityVersion=entries[0]['sf'].unity_version
                       if entries else None,
                       total=len(inventory),
                       byCategory={c: sum(1 for i in inventory if i['category'] == c)
                                   for c in sorted({i['category'] for i in inventory})},
                       byFamily={c: sum(1 for i in inventory if i['family'] == c)
                                 for c in sorted({i['family'] for i in inventory})},
                       groups=dict(text_intact=0, ripper_placeholder=0,
                                   needs_rebuild=0, builtin=sum(
                                       1 for i in inventory
                                       if i['category'] in ('unity default_resources',
                                                            'unity_builtin_extra')),
                                   note='filled in by tools/compare_shaders.py'),
                       problems=problems_total,
                       shaders=inventory), fh, indent=1, ensure_ascii=False)
        fh.write('\n')

    print('extracted %d shader objects from %s' % (len(entries), args.data))
    print('problems: %d' % problems_total)
    for inv in inventory:
        print('  %-52s %-26s props=%-2d passes=%-2d prog=%s %s'
              % ('shader_%02d' % inv['index'], inv['category'], inv['properties'],
                 inv['passes'], 'y' if inv['hasCompiledPrograms'] else 'n',
                 inv['declaredName']))

    if args.selfcheck:
        rc = selfcheck(entries, args.selfcheck)
        if rc:
            return rc
    return 1 if problems_total else 0


def selfcheck(entries, assets_dir):
    """Compare extraction against .shader files that AssetRipper exported with real text."""
    known = []
    for dirpath, _d, filenames in os.walk(assets_dir):
        for fn in filenames:
            if not fn.endswith('.shader'):
                continue
            p = os.path.join(dirpath, fn)
            txt = open(p, 'rb').read().decode('latin-1')
            if 'DummyShaderTextExporter' in txt:
                continue
            known.append((os.path.splitext(fn)[0], p, txt))
    print('\nselfcheck: %d exported shaders with real text' % len(known))
    by_name = {e['name']: e for e in entries}
    failures = 0
    for asset_name, path, txt in known:
        e = by_name.get(asset_name)
        if e is None:
            print('  MISSING in APK: %s' % asset_name)
            failures += 1
            continue
        apk_txt = e['script'].decode('latin-1')
        a = parse_shader(apk_txt)
        b = parse_shader(txt)
        drifts = compare_parsed(a, b)
        exact = apk_txt == txt
        if drifts:
            failures += 1
            print('  DRIFT %s (%s)' % (asset_name, path))
            for dline in drifts:
                print('    ' + dline)
        else:
            print('  OK    %s  bytes=%s  name, %d properties, %d subshaders, %d passes'
                  % (asset_name, 'identical' if exact else 'equal-after-normalise',
                     len(a['properties']), len(a['subshaders']),
                     sum(len(s['passes']) for s in a['subshaders'])))
            if not exact:
                failures += 1
                print('    WARNING: extracted text is not byte-identical to the exported file')
    print('selfcheck: %s' % ('FAIL' if failures else 'PASS'))
    return 1 if failures else 0


def compare_parsed(a, b):
    """Return list of human-readable drift lines between two parsed shaders."""
    out = []
    if a['name'] != b['name']:
        out.append('name: apk=%r project=%r' % (a['name'], b['name']))
    pa, pb = a['properties'], b['properties']
    if len(pa) != len(pb):
        out.append('property count: apk=%d project=%d' % (len(pa), len(pb)))
    for i in range(min(len(pa), len(pb))):
        if pa[i] != pb[i]:
            out.append('property[%d]: apk=%s project=%s'
                       % (i, json.dumps(pa[i], ensure_ascii=False),
                          json.dumps(pb[i], ensure_ascii=False)))
    if len(a['subshaders']) != len(b['subshaders']):
        out.append('subshader count: apk=%d project=%d'
                   % (len(a['subshaders']), len(b['subshaders'])))
    for si in range(min(len(a['subshaders']), len(b['subshaders']))):
        sa, sb = a['subshaders'][si], b['subshaders'][si]
        if sa['lod'] != sb['lod']:
            out.append('subshader[%d] LOD: apk=%s project=%s' % (si, sa['lod'], sb['lod']))
        if sa['tags'] != sb['tags']:
            out.append('subshader[%d] tags: apk=%s project=%s' % (si, sa['tags'], sb['tags']))
        if len(sa['passes']) != len(sb['passes']):
            out.append('subshader[%d] pass count: apk=%d project=%d'
                       % (si, len(sa['passes']), len(sb['passes'])))
        for pi in range(min(len(sa['passes']), len(sb['passes']))):
            xa, xb = sa['passes'][pi], sb['passes'][pi]
            if xa['state'] != xb['state']:
                keys = sorted(set(xa['state']) | set(xb['state']))
                for k in keys:
                    if xa['state'].get(k) != xb['state'].get(k):
                        out.append('subshader[%d].pass[%d].%s: apk=%r project=%r'
                                   % (si, pi, k, xa['state'].get(k), xb['state'].get(k)))
            if xa['setTextures'] != xb['setTextures']:
                out.append('subshader[%d].pass[%d].SetTexture: apk=%s project=%s'
                           % (si, pi, json.dumps(xa['setTextures'], ensure_ascii=False),
                              json.dumps(xb['setTextures'], ensure_ascii=False)))
    return out


if __name__ == '__main__':
    sys.exit(main())
