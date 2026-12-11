#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
scene_content.py — read-only content audit of Unity scenes (text YAML, no editor).

Per scene it reports:
  * composition (GameObject/Transform/MeshFilter/MeshRenderer/colliders/
    MonoBehaviour/Light/Camera/ParticleSystem) and compares it with scene-audit.json;
  * diversity of GameObject names (unique count, top-15);
  * geometry: MeshFilter.m_Mesh refs (GUID/fileID), unique meshes, vertex counts
    (m_VertexCount from Assets/**/*.asset), empty mesh slots, static-batch subsets
    (m_SubsetIndices) and objects sharing one mesh;
  * positions: local (0,0,0), world (0,0,0), duplicated world positions,
    bounding box over world positions, sentinel outliers (|coord| > 1e5);
  * scales: identity (1,1,1), degenerate (a zero component);
  * similarity: hashes of the name multiset / name set / mesh set per scene;
  * isolation: dangling local fileID refs (point outside the scene file),
    transforms without GameObject and vice versa, hierarchy cycles.

Unity YAML is parsed line by line: a document starts with
    --- !u!<classID> &<fileID>
and the next line is "<TypeName>:".  No external YAML library is needed.

Usage:
    python3 tools/scene_content.py client \
        --json exports/scene-content.json \
        --md docs/scene-content.md

Reads the project only; writes nothing unless --json/--md is given.
"""

import argparse
import collections
import datetime
import hashlib
import json
import os
import re
import statistics
import sys

HEADER_RE = re.compile(r'^--- !u!(\d+) &(-?\d+)')
NUM = r'(-?(?:\d+(?:\.\d*)?|\.\d+)(?:[eE][-+]?\d+)?)'
RE_LOCPOS = re.compile(r'^  m_LocalPosition: \{x: %s, y: %s, z: %s\}' % (NUM, NUM, NUM))
RE_LOCROT = re.compile(r'^  m_LocalRotation: \{x: %s, y: %s, z: %s, w: %s\}' % (NUM, NUM, NUM, NUM))
RE_LOCSCALE = re.compile(r'^  m_LocalScale: \{x: %s, y: %s, z: %s\}' % (NUM, NUM, NUM))
RE_GO = re.compile(r'^  m_GameObject: \{fileID: (-?\d+)\}')
RE_FATHER = re.compile(r'^  m_Father: \{fileID: (-?\d+)\}')
RE_MESH = re.compile(r'^  m_Mesh: \{fileID: (-?\d+)(?:, guid: ([0-9a-f]{32}))?')
RE_REF = re.compile(r'\{fileID: (-?\d+)(?:, guid: ([0-9a-f]{32}))?[^}]*\}')
RE_VCOUNT = re.compile(rb'\n\s*m_VertexCount: (\d+)')

SETTINGS_TYPES = {
    'SceneSettings', 'RenderSettings', 'LightmapSettings',
    'NavMeshSettings', 'HaloManager',
}
RENDERER_TYPES = {'MeshRenderer', 'SkinnedMeshRenderer', 'ParticleSystemRenderer',
                  'LineRenderer', 'TrailRenderer'}
COLLIDER_TYPES = {'BoxCollider', 'SphereCollider', 'CapsuleCollider', 'MeshCollider',
                  'WheelCollider', 'TerrainCollider', 'CharacterController'}
# GUILayer was removed in Unity 5; the editor silently drops it on load, so the
# Unity audit (GetComponents) never sees it.  Excluded from the components count.
DEPRECATED_TYPES = {'GUILayer'}
BUILTIN_GUID = '0000000000000000e000000000000000'
OUTLIER = 1.0e5
EPS = 1e-6


# ---------------------------------------------------------------- math helpers
def qmul(a, b):
    ax, ay, az, aw = a
    bx, by, bz, bw = b
    return (
        aw * bx + ax * bw + ay * bz - az * by,
        aw * by - ax * bz + ay * bw + az * bx,
        aw * bz + ax * by - ay * bx + az * bw,
        aw * bw - ax * bx - ay * by - az * bz,
    )


def qrot(q, v):
    x, y, z, w = q
    vx, vy, vz = v
    tx = 2.0 * (y * vz - z * vy)
    ty = 2.0 * (z * vx - x * vz)
    tz = 2.0 * (x * vy - y * vx)
    return (vx + w * tx + y * tz - z * ty,
            vy + w * ty + z * tx - x * tz,
            vz + w * tz + x * ty - y * tx)


def sha1(text):
    return hashlib.sha1(text.encode('utf-8')).hexdigest()


def fmt_num(v):
    if v == int(v):
        return str(int(v))
    return ('%.3f' % v).rstrip('0').rstrip('.')


def median(values):
    return statistics.median(values) if values else 0


# ------------------------------------------------------------- yaml iteration
def iter_docs(path):
    """Yield (class_id, file_id, type_name, body_lines)."""
    cls = fid = None
    typ = None
    body = []
    with open(path, 'r', encoding='utf-8', errors='replace') as f:
        for line in f:
            m = HEADER_RE.match(line)
            if m:
                if cls is not None:
                    yield cls, fid, typ, body
                cls, fid, typ, body = int(m.group(1)), int(m.group(2)), None, []
            else:
                if typ is None and line[:1] not in (' ', '\t', '\n', '\r', ''):
                    typ = line.strip().rstrip(':')
                body.append(line)
    if cls is not None:
        yield cls, fid, typ, body


def vec3(regex, line):
    m = regex.match(line)
    return tuple(float(m.group(i)) for i in (1, 2, 3)) if m else None


# --------------------------------------------------------------- mesh assets
def load_mesh_vertex_counts(project):
    """guid -> {'fileID': fid, 'vcounts': {fid: vcount}, 'paths': [...]}"""
    meshes = {}
    unreadable = []
    for dirpath, dirnames, filenames in os.walk(os.path.join(project, 'Assets')):
        dirnames[:] = [d for d in dirnames if not d.startswith('.')]
        for fn in filenames:
            if not fn.endswith('.asset'):
                continue
            p = os.path.join(dirpath, fn)
            guid = None
            try:
                with open(p + '.meta', 'r', encoding='utf-8', errors='replace') as mf:
                    for line in mf:
                        if line.startswith('guid: '):
                            guid = line.split(':', 1)[1].strip()
                            break
            except OSError:
                unreadable.append({'path': os.path.relpath(p, project), 'reason': 'no meta'})
                continue
            try:
                with open(p, 'rb') as f:
                    data = f.read()
            except OSError as exc:
                unreadable.append({'path': os.path.relpath(p, project), 'reason': str(exc)})
                continue
            if b'--- !u!43 &' not in data:
                continue  # not a mesh asset
            hdr = HEADER_RE.match(data.decode('utf-8', 'replace').split('\n', 1)[0])
            fid = int(hdr.group(2)) if hdr else 0
            vc = RE_VCOUNT.search(data)
            entry = meshes.setdefault(guid, {'fileID': fid, 'vcounts': {}, 'paths': []})
            entry['vcounts'][fid] = int(vc.group(1)) if vc else None
            entry['paths'].append(os.path.relpath(p, project))
    return meshes, unreadable


# ------------------------------------------------------------------ the audit
def audit_scene(project, scene_rel, build_index, mesh_by_guid):
    path = os.path.join(project, scene_rel)
    doc_ids = set()
    type_count = collections.Counter()
    go_names = collections.Counter()
    go_name_by_id = {}
    go_ids = set()
    go_transforms = {}
    transforms = {}
    meshfilters = []          # (go_fid, mesh_key or None)
    subsets_by_go = {}        # go_fid -> m_SubsetIndices hex string
    local_refs = collections.Counter()
    guid_refs = collections.Counter()
    dangling_ctx = collections.Counter()

    for cls, fid, typ, body in iter_docs(path):
        doc_ids.add(fid)
        type_count[typ] += 1
        if typ == 'GameObject':
            go_ids.add(fid)
            name = ''
            for line in body:
                if line.startswith('  m_Name: '):
                    name = line[len('  m_Name: '):].rstrip('\n')
                    break
            go_names[name] += 1
            go_name_by_id[fid] = name
        elif typ in ('Transform', 'RectTransform'):
            pos = rot = scale = go = father = None
            for line in body:
                if line.startswith('  m_LocalPosition: '):
                    pos = vec3(RE_LOCPOS, line)
                elif line.startswith('  m_LocalRotation: '):
                    m = RE_LOCROT.match(line)
                    if m:
                        rot = tuple(float(x) for x in m.groups())
                elif line.startswith('  m_LocalScale: '):
                    scale = vec3(RE_LOCSCALE, line)
                elif line.startswith('  m_GameObject: '):
                    m = RE_GO.match(line)
                    go = int(m.group(1)) if m else None
                elif line.startswith('  m_Father: '):
                    m = RE_FATHER.match(line)
                    father = int(m.group(1)) if m else None
            transforms[fid] = {
                'class': typ, 'go': go, 'father': father,
                'pos': pos or (0.0, 0.0, 0.0),
                'rot': rot or (0.0, 0.0, 0.0, 1.0),
                'scale': scale or (1.0, 1.0, 1.0),
            }
            if go is not None:
                go_transforms.setdefault(go, []).append(fid)
        elif typ == 'MeshFilter':
            mesh = None
            go = None
            for line in body:
                if line.startswith('  m_Mesh: '):
                    m = RE_MESH.match(line)
                    if m:
                        mfid = int(m.group(1))
                        mguid = m.group(2)
                        mesh = (mguid, mfid) if (mguid and mfid) else None
                elif line.startswith('  m_GameObject: '):
                    m = RE_GO.match(line)
                    go = int(m.group(1)) if m else None
            meshfilters.append((go, mesh))
        elif typ == 'MeshRenderer':
            go = None
            subset = None
            for line in body:
                if line.startswith('  m_GameObject: '):
                    m = RE_GO.match(line)
                    go = int(m.group(1)) if m else None
                elif line.startswith('  m_SubsetIndices:'):
                    subset = line.split(':', 1)[1].strip()
            if go is not None and subset:
                subsets_by_go[go] = subset

        for line in body:
            if '{fileID:' not in line:
                continue
            for m in RE_REF.finditer(line):
                tgt = int(m.group(1))
                if m.group(2):
                    guid_refs[m.group(2)] += 1
                elif tgt:
                    local_refs[tgt] += 1
                    if tgt not in doc_ids and len(dangling_ctx) < 400:
                        dangling_ctx['%s:%d' % (typ, tgt)] += 1

    # ---- dangling local references (doc_ids is only complete after the pass)
    dangling = [k for k in local_refs if k not in doc_ids]
    dangling_examples = []
    for key, n in dangling_ctx.most_common(10):
        typ, tgt = key.rsplit(':', 1)
        if int(tgt) in doc_ids:
            continue
        dangling_examples.append({'from': typ, 'target': int(tgt), 'refs': n})

    # ---- hierarchy and world space
    children = collections.defaultdict(list)
    roots = []
    orphan_transforms = []
    for tfid, t in transforms.items():
        f = t['father']
        if not f:
            roots.append(tfid)
        elif f in transforms:
            children[f].append(tfid)
        else:
            orphan_transforms.append({'transform': tfid, 'father': f})

    world = {}
    stack = [(r, (0.0, 0.0, 0.0), (0.0, 0.0, 0.0, 1.0), (1.0, 1.0, 1.0)) for r in roots]
    cycles = 0
    while stack:
        tfid, ppos, prot, pscale = stack.pop()
        t = transforms[tfid]
        lp, lq, ls = t['pos'], t['rot'], t['scale']
        rp = qrot(prot, (pscale[0] * lp[0], pscale[1] * lp[1], pscale[2] * lp[2]))
        wp = (ppos[0] + rp[0], ppos[1] + rp[1], ppos[2] + rp[2])
        ws = (pscale[0] * ls[0], pscale[1] * ls[1], pscale[2] * ls[2])
        wq = qmul(prot, lq)
        world[tfid] = (wp, ws)
        for c in children.get(tfid, ()):
            if c in world:
                cycles += 1
                continue
            stack.append((c, wp, wq, ws))

    # ---- positions
    world_pos = []            # (transform, position)
    local_pos = []
    for tfid, t in transforms.items():
        local_pos.append(t['pos'])
        if tfid in world:
            world_pos.append((tfid, world[tfid][0]))
    n_pos = len(world_pos)

    def near(a, b):
        return abs(a[0] - b[0]) <= EPS and abs(a[1] - b[1]) <= EPS and abs(a[2] - b[2]) <= EPS

    local_origin = sum(1 for p in local_pos if near(p, (0.0, 0.0, 0.0)))
    world_origin = sum(1 for _, p in world_pos if near(p, (0.0, 0.0, 0.0)))

    clusters = collections.Counter(tuple(round(v, 5) for v in p) for _, p in world_pos)
    top_clusters = [{'pos': list(k), 'objects': v} for k, v in clusters.most_common(5)]
    max_cluster_share = (max(clusters.values()) / n_pos) if clusters else 0.0

    outliers = []
    near_pos = []
    for tfid, p in world_pos:
        if max(abs(p[0]), abs(p[1]), abs(p[2])) > OUTLIER:
            t = transforms[tfid]
            outliers.append({'transform': tfid, 'gameObject': t['go'],
                             'name': go_name_by_id.get(t['go'], ''),
                             'position': [p[0], p[1], p[2]]})
        else:
            near_pos.append(p)
    outliers.sort(key=lambda o: -max(abs(v) for v in o['position']))

    def bbox_of(pts):
        if not pts:
            return {'min': [0, 0, 0], 'max': [0, 0, 0], 'size': [0, 0, 0]}
        xs = [p[0] for p in pts]
        ys = [p[1] for p in pts]
        zs = [p[2] for p in pts]
        return {'min': [min(xs), min(ys), min(zs)],
                'max': [max(xs), max(ys), max(zs)],
                'size': [max(xs) - min(xs), max(ys) - min(ys), max(zs) - min(zs)]}

    bbox_all = bbox_of([p for _, p in world_pos])
    bbox = bbox_of(near_pos)

    # ---- scales
    identity_scale = 0
    degenerate_scale = 0
    degenerate_names = collections.Counter()
    for t in transforms.values():
        s = t['scale']
        if abs(s[0] - 1) <= EPS and abs(s[1] - 1) <= EPS and abs(s[2] - 1) <= EPS:
            identity_scale += 1
        if abs(s[0]) <= EPS or abs(s[1]) <= EPS or abs(s[2]) <= EPS:
            degenerate_scale += 1
            degenerate_names[go_name_by_id.get(t['go'], '')] += 1

    # ---- mesh stats
    mesh_counter = collections.Counter(m for _, m in meshfilters if m)
    empty_meshes = sum(1 for _, m in meshfilters if not m)
    mesh_filter_count = len(meshfilters)
    batched = collections.Counter()
    normal = collections.Counter()
    for go, mesh in meshfilters:
        if not mesh:
            continue
        if go is not None and go in subsets_by_go:
            batched[mesh] += 1
        else:
            normal[mesh] += 1
    subset_counter = collections.Counter(subsets_by_go.values())
    dup_subset_groups = sum(1 for c in subset_counter.values() if c > 1)
    dup_subset_objects = sum(c for c in subset_counter.values() if c > 1)

    def vinfo(mesh_counter_local):
        vc_by_mesh = []
        unresolved = collections.Counter()
        for key in mesh_counter_local:
            guid, mfid = key
            ent = mesh_by_guid.get(guid)
            vc = None
            if ent:
                vc = ent['vcounts'].get(mfid)
                if vc is None and len(ent['vcounts']) == 1:
                    vc = next(iter(ent['vcounts'].values()))
            if vc is None:
                unresolved['%s:%d' % key] += mesh_counter_local[key]
            else:
                vc_by_mesh.append(vc)
        by_obj = []
        for key, n in mesh_counter_local.items():
            guid, mfid = key
            ent = mesh_by_guid.get(guid)
            vc = None
            if ent:
                vc = ent['vcounts'].get(mfid)
                if vc is None and len(ent['vcounts']) == 1:
                    vc = next(iter(ent['vcounts'].values()))
            if vc is not None:
                by_obj.extend([vc] * n)
        return ({'min': min(vc_by_mesh) if vc_by_mesh else 0,
                 'median': median(vc_by_mesh),
                 'max': max(vc_by_mesh) if vc_by_mesh else 0},
                {'min': min(by_obj) if by_obj else 0,
                 'median': median(by_obj),
                 'max': max(by_obj) if by_obj else 0},
                unresolved)

    vbymesh, vbyobj, unresolved_meshes = vinfo(mesh_counter)
    rmesh, robj, runres = vinfo(normal)

    def top_of(counter):
        if not counter:
            return None
        (g, mfid), n = counter.most_common(1)[0]
        return {'guid': g, 'fileID': mfid, 'objects': n}

    mesh_objs = sum(mesh_counter.values())
    normal_objs = sum(normal.values())

    # ---- components as the Unity audit computes them: non-Transform docs
    # attached to a GameObject, without deprecated types the editor strips
    attached = collections.Counter()
    for cls, fid, typ, body in iter_docs(path):
        if typ in ('GameObject', 'Transform', 'RectTransform'):
            continue
        if typ in SETTINGS_TYPES or typ in DEPRECATED_TYPES:
            continue
        for line in body:
            if line.startswith('  m_GameObject: '):
                attached[typ] += 1
                break

    # ---- names, similarity hashes
    unique_names = len(go_names)
    go_count = type_count.get('GameObject', 0)
    top_names = [[n, c] for n, c in go_names.most_common(15)]
    name_multiset = sha1('\n'.join('%s\t%d' % (n, c) for n, c in sorted(go_names.items())))
    name_set = sha1('\n'.join(sorted(go_names)))
    mesh_set = sha1('\n'.join(sorted('%s:%d' % k for k in mesh_counter)))

    collider_total = sum(type_count[t] for t in COLLIDER_TYPES if t in type_count)
    renderer_total = sum(type_count[t] for t in RENDERER_TYPES if t in type_count)

    scene = {
        'scene': scene_rel,
        'sceneName': os.path.basename(scene_rel)[:-len('.unity')],
        'buildIndex': build_index,
        'totalDocs': sum(type_count.values()),
        'counts': {
            'gameObjects': go_count,
            'transforms': type_count.get('Transform', 0) + type_count.get('RectTransform', 0),
            'meshFilters': mesh_filter_count,
            'meshRenderers': type_count.get('MeshRenderer', 0),
            'skinnedMeshRenderers': type_count.get('SkinnedMeshRenderer', 0),
            'particleSystemRenderers': type_count.get('ParticleSystemRenderer', 0),
            'colliders': collider_total,
            'boxColliders': type_count.get('BoxCollider', 0),
            'meshColliders': type_count.get('MeshCollider', 0),
            'capsuleColliders': type_count.get('CapsuleCollider', 0),
            'monoBehaviours': type_count.get('MonoBehaviour', 0),
            'lights': type_count.get('Light', 0),
            'cameras': type_count.get('Camera', 0),
            'particleSystems': type_count.get('ParticleSystem', 0),
            'audioSources': type_count.get('AudioSource', 0),
            'animations': type_count.get('Animation', 0),
            'rigidbodies': type_count.get('Rigidbody', 0),
            'textMeshes': type_count.get('TextMesh', 0),
            'renderers': renderer_total,
            'componentsEffective': sum(attached.values()),
        },
        'roots': len(roots),
        'names': {
            'unique': unique_names,
            'duplicateObjects': go_count - unique_names,
            'top': top_names,
            'distinctRatio': round(unique_names / go_count, 4) if go_count else 0.0,
        },
        'meshes': {
            'referenced': mesh_objs,
            'unique': len(mesh_counter),
            'empty': empty_meshes,
            'emptyShare': round(empty_meshes / mesh_filter_count, 4) if mesh_filter_count else 0.0,
            'staticBatch': {
                'objects': sum(batched.values()),
                'distinctSubsets': len(subset_counter),
                'duplicateSubsetGroups': dup_subset_groups,
                'duplicateSubsetObjects': dup_subset_objects,
            },
            'normalObjects': normal_objs,
            'normalUnique': len(normal),
            'topMesh': top_of(mesh_counter),
            'topMeshShare': round(top_of(mesh_counter)['objects'] / mesh_objs, 4)
                            if top_of(mesh_counter) and mesh_objs else 0.0,
            'topNormalMesh': top_of(normal),
            'topNormalShare': round(top_of(normal)['objects'] / normal_objs, 4)
                              if top_of(normal) and normal_objs else 0.0,
            'verticesByMesh': vbymesh,
            'verticesByObject': vbyobj,
            'verticesNormalByMesh': rmesh,
            'unresolved': [{'mesh': k, 'objects': n, 'builtin': k.startswith(BUILTIN_GUID)}
                           for k, n in unresolved_meshes.items()],
        },
        'positions': {
            'localOrigin': local_origin,
            'worldOrigin': world_origin,
            'worldOriginShare': round(world_origin / n_pos, 4) if n_pos else 0.0,
            'distinctWorldPositions': len(clusters),
            'maxClusterShare': round(max_cluster_share, 4),
            'topClusters': top_clusters,
            'bbox': bbox,
            'bboxAll': bbox_all,
            'outliers': outliers[:10],
            'outlierCount': len(outliers),
        },
        'scales': {
            'identity': identity_scale,
            'identityShare': round(identity_scale / len(transforms), 4) if transforms else 0.0,
            'degenerate': degenerate_scale,
            'degenerateNames': [[n, c] for n, c in degenerate_names.most_common(5)],
        },
        'isolation': {
            'danglingLocalRefs': len(dangling),
            'danglingRefs': dangling[:50],
            'danglingExamples': dangling_examples,
            'orphanTransformCount': len(orphan_transforms),
            'orphanTransforms': orphan_transforms[:50],
            'transformsWithoutGameObject': sum(1 for t in transforms.values() if not t['go']),
            'gameObjectsWithoutTransform': sum(1 for g in go_ids if g not in go_transforms),
            'transformCycles': cycles,
            'guidRefCount': len(guid_refs),
        },
        'hashes': {
            'nameMultiset': name_multiset,
            'nameSet': name_set,
            'meshSet': mesh_set,
        },
    }
    scene['verdict'], scene['reasons'], scene['notes'] = judge(scene)
    return scene


def judge(s):
    """Return (verdict, reasons, notes).  Thresholds are documented in the MD output."""
    obj = s['counts']['gameObjects']
    pos = s['positions']
    meshes = s['meshes']
    uniq_names = s['names']['unique']
    bbox = pos['bbox']['size']
    reasons = []
    notes = []

    # ---- hard defects
    if s['isolation']['danglingLocalRefs']:
        reasons.append('висячие локальные fileID: %d' % s['isolation']['danglingLocalRefs'])
    if s['isolation']['orphanTransformCount']:
        reasons.append('трансформы с битым родителем: %d' % s['isolation']['orphanTransformCount'])
    if s['isolation']['transformsWithoutGameObject']:
        reasons.append('трансформы без GameObject: %d'
                       % s['isolation']['transformsWithoutGameObject'])
    if s['isolation']['gameObjectsWithoutTransform']:
        reasons.append('GameObject без Transform: %d'
                       % s['isolation']['gameObjectsWithoutTransform'])
    if s['isolation']['transformCycles']:
        reasons.append('циклы в иерархии: %d' % s['isolation']['transformCycles'])
    if obj >= 20 and pos['worldOriginShare'] >= 0.85:
        reasons.append('%d%% объектов в (0,0,0)' % round(pos['worldOriginShare'] * 100))
    if obj >= 20 and pos['maxClusterShare'] >= 0.9:
        reasons.append('%d%% объектов в одной точке' % round(pos['maxClusterShare'] * 100))
    if obj >= 20 and uniq_names <= 3:
        reasons.append('всего %d уникальных имён на %d объектов' % (uniq_names, obj))
    if meshes['normalObjects'] >= 20 and meshes['normalUnique'] == 1:
        reasons.append('вся обычная геометрия (%d объектов) на одном меше'
                       % meshes['normalObjects'])
    if obj >= 10 and max(bbox) <= EPS:
        reasons.append('bbox нулевой при %d объектах' % obj)
    if reasons:
        return 'сломано', reasons, notes

    # ---- warning signs
    top_name_share = (s['names']['top'][0][1] / obj) if (obj and s['names']['top']) else 0.0
    if obj >= 20 and pos['worldOriginShare'] >= 0.5:
        reasons.append('%d%% объектов в (0,0,0)' % round(pos['worldOriginShare'] * 100))
    if obj >= 20 and pos['maxClusterShare'] >= 0.5:
        reasons.append('%d%% объектов в одной точке' % round(pos['maxClusterShare'] * 100))
    if obj >= 20 and s['names']['distinctRatio'] < 0.1:
        reasons.append('имена почти не различаются: %d%% уникальных'
                       % round(s['names']['distinctRatio'] * 100))
    if obj >= 20 and top_name_share >= 0.5:
        reasons.append('одно имя у %d%% объектов ("%s")'
                       % (round(top_name_share * 100), s['names']['top'][0][0]))
    if s['counts']['meshFilters'] >= 20 and meshes['emptyShare'] >= 0.2:
        reasons.append('%d%% MeshFilter с пустым sharedMesh (%d из %d)'
                       % (round(meshes['emptyShare'] * 100), meshes['empty'],
                          s['counts']['meshFilters']))
    if meshes['normalObjects'] >= 50 and meshes['topNormalShare'] >= 0.9 \
            and s['names']['distinctRatio'] < 0.3:
        reasons.append('%d%% обычных рендереров на одном меше'
                       % round(meshes['topNormalShare'] * 100))
    if meshes['staticBatch']['objects'] >= 20:
        dup = meshes['staticBatch']['duplicateSubsetObjects']
        if dup / meshes['staticBatch']['objects'] >= 0.2:
            reasons.append('static batch: %d объектов повторяют одни и те же subset'
                           % dup)
    if obj >= 20 and max(bbox) <= 2.0:
        reasons.append('вся сцена в кубе %.2f ед. при %d объектах' % (max(bbox), obj))
    if reasons:
        return 'подозрительно', reasons, notes

    # ---- technical notes that do not change the verdict
    if pos['outlierCount']:
        notes.append('%d объект(ов) в «сторожевой» точке (|coord| > 1e5), макс. %s'
                     % (pos['outlierCount'],
                        fmt_num(max(abs(v) for v in pos['outliers'][0]['position']))))
    if s['scales']['degenerate']:
        notes.append('вырожденный масштаб у %d (%s)' % (
            s['scales']['degenerate'],
            ', '.join('%s×%d' % (n, c) for n, c in s['scales']['degenerateNames'])))
    if meshes['staticBatch']['objects']:
        notes.append('static batch: %d объектов, %d различных subset'
                     % (meshes['staticBatch']['objects'],
                        meshes['staticBatch']['distinctSubsets']))
    if obj < 20:
        notes.append('малая сцена (%d объектов) — загрузочная/служебная, не локация' % obj)
    return 'ок', [], notes


# ----------------------------------------------------------------- comparison
def compare_with_audit(scenes, audit_path):
    try:
        with open(audit_path, 'r', encoding='utf-8') as f:
            audit = json.load(f)
    except (OSError, ValueError) as exc:
        return {'available': False, 'error': str(exc), 'mismatches': []}
    by_path = {s['scenePath']: s for s in audit.get('scenes', [])}
    fields = [
        ('gameObjects', lambda a: a['gameObjects'], lambda s: s['counts']['gameObjects']),
        ('monoBehaviours', lambda a: a['monoBehaviours'], lambda s: s['counts']['monoBehaviours']),
        ('renderers', lambda a: a['renderers'], lambda s: s['counts']['renderers']),
        ('emptyMeshes', lambda a: a['emptyMeshes'], lambda s: s['meshes']['empty']),
        ('yamlDocs', lambda a: a['yamlDocs'], lambda s: s['totalDocs']),
        ('roots', lambda a: a['roots'], lambda s: s['roots']),
        ('yamlGameObjects', lambda a: a['yamlGameObjects'], lambda s: s['counts']['gameObjects']),
        ('yamlMonoBehaviours', lambda a: a['yamlMonoBehaviours'],
         lambda s: s['counts']['monoBehaviours']),
        ('components', lambda a: a['components'], lambda s: s['counts']['componentsEffective']),
    ]
    mismatches = []
    missing = []
    for s in scenes:
        a = by_path.get(s['scene'])
        if not a:
            missing.append(s['scene'])
            continue
        for name, af, sf in fields:
            av, sv = af(a), sf(s)
            if av != sv:
                mismatches.append({'scene': s['scene'], 'field': name,
                                   'audit': av, 'yaml': sv})
    totals = {}
    for name, af, sf in fields:
        totals[name] = {
            'audit': sum(af(a) for a in audit.get('scenes', [])),
            'yaml': sum(sf(s) for s in scenes),
        }
    return {
        'available': True,
        'auditPath': audit_path,
        'auditGenerated': audit.get('generated_utc'),
        'scenesInAudit': len(audit.get('scenes', [])),
        'missingInAudit': missing,
        'mismatchCount': len(mismatches),
        'mismatches': mismatches,
        'totals': totals,
        'allMatch': not mismatches and not missing,
    }


# ---------------------------------------------------------------- similarity
def similarity_groups(scenes):
    out = {}
    for key, label in (('nameMultiset', 'имя-мультимножество'),
                       ('nameSet', 'набор имён'),
                       ('meshSet', 'набор мешей')):
        groups = collections.defaultdict(list)
        for s in scenes:
            groups[s['hashes'][key]].append(s)
        same = []
        for h, arr in groups.items():
            if len(arr) > 1:
                same.append({
                    'hash': h,
                    'kind': label,
                    'scenes': [{'scene': x['scene'], 'buildIndex': x['buildIndex'],
                                'gameObjects': x['counts']['gameObjects'],
                                'uniqueNames': x['names']['unique'],
                                'uniqueMeshes': x['meshes']['unique'],
                                'referencedMeshes': x['meshes']['referenced']} for x in arr],
                })
        same.sort(key=lambda g: -len(g['scenes']))
        out[key] = same
    return out


# --------------------------------------------------------------------- output
def build_markdown(project, scenes, groups, comparison, mesh_meta, generated):
    lines = []
    w = lines.append
    total_obj = sum(s['counts']['gameObjects'] for s in scenes)
    total_batched = sum(s['meshes']['staticBatch']['objects'] for s in scenes)
    ok = sum(1 for s in scenes if s['verdict'] == 'ок')
    susp = sum(1 for s in scenes if s['verdict'] == 'подозрительно')
    bad = sum(1 for s in scenes if s['verdict'] == 'сломано')
    w('# Содержимое сцен: состав, геометрия, позиции, изоляция')
    w('')
    w('Дата: %s. Проект `%s` (Unity 2021.3.45f2). Сцены разобраны как текст YAML,'
      ' редактор не запускался, в `client/` ничего не писалось.' % (generated, project))
    w('')
    w('Скрипт: `tools/scene_content.py` (Python 3, stdlib). Машинные данные:'
      ' `exports/scene-content.json`.')
    w('')
    w('## Итог')
    w('')
    w('- сцен: **%d**, GameObject: **%d**, из них в static batch: %d;'
      % (len(scenes), total_obj, total_batched))
    w('- **ок: %d**, подозрительно: **%d**, сломано: **%d**;' % (ok, susp, bad))
    w('- меш-ассетов прочитано: %d, объектов с неразрешённым мешом (встроенные): %d;'
      % (mesh_meta['assets'], mesh_meta['unresolvedRefs']))
    w('- сверка с `exports/scene-audit.json`: %s.'
      % ('все числа совпали' if comparison.get('allMatch') else
         'расхождений %d' % comparison.get('mismatchCount', 0)))
    w('')
    w('## Как считалось')
    w('')
    w('- **Состав**: документы YAML по типу. `components` — компоненты, привязанные к'
      ' GameObject, без Transform и без `GUILayer` (удалён из Unity 5, редактор его'
      ' отбрасывает при загрузке, поэтому аудит его не видел; 3 таких документа).')
    w('- **Разнообразие**: `m_Name` GameObject\'ов; уникальные и топ-15 (топ-15 полностью'
      ' в JSON, в таблице — самое частое имя).')
    w('- **Геометрия**: ссылки `MeshFilter.m_Mesh {guid, fileID}`; вершинность — из'
      ' `m_VertexCount` меш-ассетов `Assets/**/*.asset`. Отдельно считаются объекты'
      ' static batch (`m_SubsetIndices` непустой): у них один общий combined-меш, но'
      ' разные subset-диапазоны — это штатная сериализация, а не «всё слиплось».')
    w('- **Позиции**: `m_LocalPosition` и мировые позиции (обход иерархии, T*R*S'
      ' с кватернионами). Bbox — по мировым позициям без «сторожевых» точек'
      ' (|координата| > 1e5); выбросы перечислены отдельно.')
    w('- **Масштабы**: `m_LocalScale`; вырожденный — любой компонент 0.')
    w('- **Похожесть**: sha1 мультимножества имён, набора имён, набора мешей.')
    w('- **Изоляция**: каждый локальный `{fileID: N}` без guid сверяется с набором'
      ' документов своей сцены; ссылка на отсутствующий документ = висячая.')
    w('')
    w('Пороги вердикта:')
    w('')
    w('- **сломано**: висячие локальные fileID, трансформ без GameObject или наоборот,'
      ' цикл иерархии, ≥85% объектов в (0,0,0) при ≥20 объектах, ≥90% в одной точке,'
      ' ≤3 уникальных имён при ≥20 объектах, вся обычная геометрия на одном меше'
      ' (≥20 объектов), нулевой bbox при ≥10 объектах;')
    w('- **подозрительно**: ≥50% в (0,0,0) или в одной точке, <10% уникальных имён,'
      ' одно имя у ≥50% объектов, ≥20% MeshFilter с пустым sharedMesh, ≥90% обычных'
      ' рендереров на одном меше при <30% уникальных имён, повторяющиеся subset в'
      ' static batch, вся сцена в кубе 2 ед. при ≥20 объектах;')
    w('- **ок**: ни одного признака выше. Технические особенности (static batch,'
      ' сторожевые координаты, вырожденный масштаб у источников света, малые'
      ' служебные сцены) идут в примечания и вердикт не меняют.')
    w('')
    w('## Таблица по 72 сценам')
    w('')
    w('`%` — доля объектов ровно в мировой точке (0,0,0). Bbox — размер по X×Y×Z.'
      ' «Батч» — объектов static batch (общий combined-меш с разными subset).')
    w('')
    w('| # | сцена | объектов | уник. имён | топ-имя | мешей | уник. мешей | батч | % в 0,0,0 | bbox | вердикт |')
    w('|---:|---|---:|---:|---|---:|---:|---:|---:|---|---|')
    for s in scenes:
        top = s['names']['top'][0] if s['names']['top'] else ['—', 0]
        b = s['positions']['bbox']['size']
        w('| %d | `%s` | %d | %d | %s (%d) | %d | %d | %d | %.0f%% | %s×%s×%s | %s |' % (
            s['buildIndex'], s['sceneName'], s['counts']['gameObjects'],
            s['names']['unique'], top[0].replace('|', '\\|')[:30], top[1],
            s['meshes']['referenced'], s['meshes']['unique'],
            s['meshes']['staticBatch']['objects'],
            s['positions']['worldOriginShare'] * 100,
            fmt_num(b[0]), fmt_num(b[1]), fmt_num(b[2]),
            s['verdict']))
    w('')
    w('## Найденные аномалии')
    w('')
    any_anom = False
    for s in scenes:
        if s['verdict'] == 'ок' and not s['notes']:
            continue
        any_anom = True
        w('### `%s` — %s' % (s['sceneName'], s['verdict']))
        w('')
        w('- путь: `%s`, buildIndex %d' % (s['scene'], s['buildIndex']))
        if s['reasons']:
            w('- признаки: %s' % '; '.join(s['reasons']))
        if s['notes']:
            w('- примечания: %s' % '; '.join(s['notes']))
        w('- объекты: %d, имена: %d уникальных, меши: %d уникальных из %d ссылок,'
          ' пустые меши: %d (%.0f%%)' % (
              s['counts']['gameObjects'], s['names']['unique'],
              s['meshes']['unique'], s['meshes']['referenced'],
              s['meshes']['empty'], s['meshes']['emptyShare'] * 100))
        bat = s['meshes']['staticBatch']
        if bat['objects']:
            w('- static batch: %d объектов, %d различных subset, повторов subset: %d'
              % (bat['objects'], bat['distinctSubsets'], bat['duplicateSubsetObjects']))
        w('- вершины мешей (по уникальным мешам): min %d / median %s / max %d' % (
            s['meshes']['verticesByMesh']['min'],
            fmt_num(s['meshes']['verticesByMesh']['median']),
            s['meshes']['verticesByMesh']['max']))
        w('- 0,0,0: локально %d, в мире %d (%.0f%%), самое плотное скопление %d (%.0f%%),'
          ' bbox %s×%s×%s' % (
              s['positions']['localOrigin'], s['positions']['worldOrigin'],
              s['positions']['worldOriginShare'] * 100,
              s['positions']['topClusters'][0]['objects'] if s['positions']['topClusters'] else 0,
              max((c['objects'] for c in s['positions']['topClusters']), default=0)
              / max(1, s['counts']['transforms']) * 100,
              fmt_num(s['positions']['bbox']['size'][0]),
              fmt_num(s['positions']['bbox']['size'][1]),
              fmt_num(s['positions']['bbox']['size'][2])))
        if s['positions']['topClusters']:
            c = s['positions']['topClusters'][0]
            w('- топ-скопление: %s — %d объектов' % (c['pos'], c['objects']))
        if s['positions']['outliers']:
            o = s['positions']['outliers'][0]
            w('- «сторожевой» объект: `%s` (GameObject %s, Transform %s) в %s'
              % (o['name'], o['gameObject'], o['transform'],
                 [fmt_num(v) for v in o['position']]))
        if s['isolation']['danglingExamples']:
            w('- висячие ссылки: %s' % ', '.join(
                '%s→%d (×%d)' % (e['from'], e['target'], e['refs'])
                for e in s['isolation']['danglingExamples'][:5]))
        w('')
    if not any_anom:
        w('Аномалий не найдено.')
        w('')
    w('## Похожесть сцен между собой')
    w('')
    w('Сравнение по трём хешам. Совпадение набора имён у двух больших уровней означало бы'
      ' копию; совпадение пустого набора мешей у двух крошечных сцен — нормальный признак'
      ' заглушек.')
    w('')
    for key, title in (('nameMultiset', 'Одинаковое мультимножество имён'),
                       ('nameSet', 'Одинаковый набор имён'),
                       ('meshSet', 'Одинаковый набор мешей')):
        w('### %s' % title)
        w('')
        if not groups[key]:
            w('Групп с >1 сценой нет.')
            w('')
            continue
        for g in groups[key]:
            desc = ', '.join('`%s` (%d) — %d объектов, %d имён, %d/%d мешей'
                             % (x['scene'].split('/')[-1][:-6], x['buildIndex'],
                                x['gameObjects'], x['uniqueNames'],
                                x['uniqueMeshes'], x['referencedMeshes'])
                             for x in g['scenes'])
            w('- %d сцены: %s' % (len(g['scenes']), desc))
        w('')
    w('## Ссылки между сценами')
    w('')
    cross = [s for s in scenes if s['isolation']['danglingLocalRefs']]
    w('Локальные `{fileID: N}` без guid в каждой сцене сверены с документами этой же'
      ' сцены. Внешние ссылки в Unity всегда несут guid файла, поэтому ссылка без guid на'
      ' отсутствующий документ означает ссылку на объект из другого файла (или битую).')
    w('')
    if cross:
        w('Найдено: %d сцен.' % len(cross))
        for s in cross:
            w('- `%s`: %d висячих fileID' % (s['sceneName'], s['isolation']['danglingLocalRefs']))
    else:
        w('Висячих ссылок нет ни в одной сцене — сцены изолированы.')
    w('')
    w('## Сверка с exports/scene-audit.json')
    w('')
    if not comparison.get('available'):
        w('Недоступен: %s' % comparison.get('error'))
    else:
        w('Сверка по scenePath: gameObjects, monoBehaviours, renderers, emptyMeshes,'
          ' yamlDocs, roots, yamlGameObjects, yamlMonoBehaviours, components.')
        w('')
        w('| поле | в аудите | по YAML |')
        w('|---|---:|---:|')
        for name, t in comparison['totals'].items():
            w('| %s | %s | %s |' % (name, t['audit'], t['yaml']))
        w('')
        if comparison['allMatch']:
            w('Расхождений нет ни по одной сцене и ни по одному полю.')
        else:
            w('Расхождений: %d.' % comparison['mismatchCount'])
            for m in comparison['mismatches'][:40]:
                w('- `%s`: %s — аудит %s, YAML %s'
                  % (m['scene'], m['field'], m['audit'], m['yaml']))
    w('')
    w('## Сцены, которые выглядят как разные локации')
    w('')
    good = [s for s in scenes if s['verdict'] == 'ок' and s['counts']['gameObjects'] >= 20]
    w('Вердикт «ок» и не заглушка (%d сцен): много разных имён, несколько разных мешей,'
      ' объекты разнесены в пространстве, ссылки замкнуты внутри сцены.' % len(good))
    w('')
    for s in good:
        w('- `%s` (%d объектов, %d мешей, bbox %s×%s×%s)'
          % (s['sceneName'], s['counts']['gameObjects'], s['meshes']['unique'],
             fmt_num(s['positions']['bbox']['size'][0]),
             fmt_num(s['positions']['bbox']['size'][1]),
             fmt_num(s['positions']['bbox']['size'][2])))
    w('')
    w('## Полные топ-15 имён и скопления')
    w('')
    w('Для каждой сцены топ-15 имён и топ-5 скоплений позиций лежат в'
      ' `exports/scene-content.json` (`names.top`, `positions.topClusters`).')
    w('')
    return '\n'.join(lines) + '\n'


def main(argv=None):
    ap = argparse.ArgumentParser(description=__doc__,
                                 formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument('project', nargs='?', default='client', help='Unity project dir')
    ap.add_argument('--json', default=None, help='write JSON here')
    ap.add_argument('--md', default=None, help='write markdown here')
    ap.add_argument('--audit', default='exports/scene-audit.json',
                    help='scene-audit.json to compare with')
    args = ap.parse_args(argv)

    project = os.path.abspath(args.project)
    if not os.path.isdir(os.path.join(project, 'Assets')):
        ap.error('no Assets/ in %s' % project)

    scenes = []
    for dirpath, dirnames, filenames in os.walk(os.path.join(project, 'Assets')):
        dirnames[:] = [d for d in dirnames if not d.startswith('.')]
        for fn in filenames:
            if fn.endswith('.unity'):
                scenes.append(os.path.relpath(os.path.join(dirpath, fn), project))
    scenes.sort()

    build_order = {}
    bs = os.path.join(project, 'ProjectSettings', 'EditorBuildSettings.asset')
    try:
        with open(bs, 'r', encoding='utf-8', errors='replace') as f:
            idx = 0
            for line in f:
                m = re.search(r'path: (Assets/.*\.unity)\s*$', line)
                if m:
                    build_order[m.group(1)] = idx
                    idx += 1
    except OSError:
        pass
    scenes.sort(key=lambda p: (build_order.get(p, 10 ** 6), p))

    print('scenes: %d' % len(scenes), file=sys.stderr)
    mesh_by_guid, mesh_unreadable = load_mesh_vertex_counts(project)
    print('mesh assets: %d guid(s), %d unreadable' % (len(mesh_by_guid), len(mesh_unreadable)),
          file=sys.stderr)

    results = []
    unresolved_refs = 0
    for i, rel in enumerate(scenes):
        st = audit_scene(project, rel, build_order.get(rel, -1), mesh_by_guid)
        unresolved_refs += sum(m['objects'] for m in st['meshes']['unresolved'])
        results.append(st)
        print('[%2d/%d] %-58s %5d obj %4d meshes batch %4d %s'
              % (i + 1, len(scenes), st['sceneName'][:58],
                 st['counts']['gameObjects'], st['meshes']['unique'],
                 st['meshes']['staticBatch']['objects'], st['verdict']),
              file=sys.stderr)

    groups = similarity_groups(results)
    comparison = compare_with_audit(results, args.audit)
    generated = datetime.datetime.now(datetime.timezone.utc).strftime('%Y-%m-%dT%H:%M:%SZ')

    totals = {
        'scenes': len(results),
        'gameObjects': sum(s['counts']['gameObjects'] for s in results),
        'transforms': sum(s['counts']['transforms'] for s in results),
        'meshFilters': sum(s['counts']['meshFilters'] for s in results),
        'meshRenderers': sum(s['counts']['meshRenderers'] for s in results),
        'colliders': sum(s['counts']['colliders'] for s in results),
        'monoBehaviours': sum(s['counts']['monoBehaviours'] for s in results),
        'lights': sum(s['counts']['lights'] for s in results),
        'cameras': sum(s['counts']['cameras'] for s in results),
        'particleSystems': sum(s['counts']['particleSystems'] for s in results),
        'emptyMeshFilters': sum(s['meshes']['empty'] for s in results),
        'staticBatchObjects': sum(s['meshes']['staticBatch']['objects'] for s in results),
        'outlierObjects': sum(s['positions']['outlierCount'] for s in results),
        'ok': sum(1 for s in results if s['verdict'] == 'ок'),
        'suspicious': sum(1 for s in results if s['verdict'] == 'подозрительно'),
        'broken': sum(1 for s in results if s['verdict'] == 'сломано'),
    }
    payload = {
        'stage': 'scene-content',
        'generated_utc': generated,
        'project': project,
        'unity': '2021.3.45f2',
        'method': {
            'parser': 'tools/scene_content.py, line parser of Unity YAML documents',
            'meshVertices': 'm_VertexCount from Mesh documents in Assets/**/*.asset',
            'staticBatch': 'MeshRenderer.m_SubsetIndices non-empty = static batch subset',
            'worldPositions': 'hierarchy walk, T*R*S with quaternions',
            'outliers': '|world coordinate| > 1e5 excluded from bbox',
            'similarity': 'sha1 of name multiset / name set / mesh set',
            'verdict': 'see docs/scene-content.md',
        },
        'totals': totals,
        'meshAssets': {
            'guids': len(mesh_by_guid),
            'unreadable': mesh_unreadable,
            'unresolvedRefs': unresolved_refs,
            'unresolvedIsBuiltin': True,
        },
        'scenes': results,
        'similarity': groups,
        'isolation': {
            'scenesWithDanglingRefs': sum(1 for s in results
                                          if s['isolation']['danglingLocalRefs']),
            'totalDanglingRefs': sum(s['isolation']['danglingLocalRefs'] for s in results),
        },
        'auditCompare': comparison,
        'anomalies': [{'scene': s['scene'], 'verdict': s['verdict'],
                       'reasons': s['reasons'], 'notes': s['notes']} for s in results
                      if s['verdict'] != 'ок' or s['notes']],
    }
    if args.json:
        os.makedirs(os.path.dirname(os.path.abspath(args.json)), exist_ok=True)
        with open(args.json, 'w', encoding='utf-8') as f:
            json.dump(payload, f, ensure_ascii=False, indent=1)
            f.write('\n')
        print('json: %s' % args.json, file=sys.stderr)

    if args.md:
        md = build_markdown(project, results, groups, comparison,
                            {'assets': len(mesh_by_guid), 'unresolvedRefs': unresolved_refs},
                            generated)
        os.makedirs(os.path.dirname(os.path.abspath(args.md)), exist_ok=True)
        with open(args.md, 'w', encoding='utf-8') as f:
            f.write(md)
        print('md: %s' % args.md, file=sys.stderr)

    print('totals: scenes=%d ok=%d suspicious=%d broken=%d'
          % (totals['scenes'], totals['ok'], totals['suspicious'], totals['broken']),
          file=sys.stderr)
    print('audit compare: %s' % ('match' if comparison.get('allMatch') else
                                 'mismatches=%d' % comparison.get('mismatchCount', -1)),
          file=sys.stderr)
    return 0


if __name__ == '__main__':
    sys.exit(main())
