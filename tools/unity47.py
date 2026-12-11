"""Minimal reader for Unity 4.7 serialized files (version 9, type trees stripped).

Format facts established against the 5.0.5 APK and the AssetRipper export that
byte-matches it:

  header          big-endian: metadata_size, file_size, version, data_offset
                  then 1 byte endian flag + 3 reserved (0 = body is little-endian),
                  unity_version string, target_platform i32, enable_type_tree u8(+3),
                  type_count i32 (0 here: no type trees), object_count i32
  object info     20 bytes: fileID i32, byteStart u32, byteSize u32,
                  type_index i32 (negative = script type), class_id u32
  externals       count i32, then { path: len-prefixed string, guid 16, type i32 }
  strings         i32 length + bytes (no alignment for externals, 4-byte align
                  for the ones inside objects)

Class layouts (derived from the serialized bytes and cross-checked against the
exported YAML for the same object):

  GameObject   (1)   component_count i32, (class i32, fileID i32, pathID i32)*,
                     layer i32, name string, 3 trailing bytes
  Transform    (4)   GO PPtr(8), localRotation 4f, localPosition 3f,
                     localScale 3f, children count i32 + PPtr*8, father PPtr(8)
  MeshRenderer (23)  GO PPtr(8), enabled/castShadows/receiveShadows/lightmapIndex
                     u8*4, lightmapTilingOffset 4f, materials count i32 + PPtr*8,
                     subset count i32 + i32*, staticBatchRoot PPtr(8),
                     useLightProbes u8(+3), lightProbeAnchor PPtr(8),
                     scaleInLightmap f32, sortingLayerID i32
  MeshFilter   (33)  GO PPtr(8), mesh PPtr(8)
  Mesh         (43)  name, submesh count i32 + 44 bytes each
                     {firstByte, indexCount, topology, firstVertex, vertexCount,
                      localAABB 24}, 36 bytes of bind pose / bone / flag fields,
                     index buffer (count i32 + bytes), indexFormat i32,
                     currentChannels i32, vertexCount i32, channel count i32 +
                     4 bytes each {stream, offset, format, dimension},
                     stream count i32 + 12 bytes each {channelMask, offset, stride},
                     dataSize i32, vertex data bytes

PPtr = fileID i32 (0 = same file, n = externals[n-1]) + pathID i32.
"""

import os
import struct

# Unity class IDs we read.
CLS_GAMEOBJECT = 1
CLS_TRANSFORM = 4
CLS_MESHRENDERER = 23
CLS_MESHFILTER = 33
CLS_MESH = 43


class SerializedFile:
    def __init__(self, path):
        self.path = path
        with open(path, "rb") as fh:
            self.d = fh.read()
        d = self.d
        md, fs, ver, do = struct.unpack(">IIII", d[:16])
        self.metadata_size, self.file_size, self.version, self.data_offset = md, fs, ver, do
        if ver != 9:
            raise ValueError("%s: unexpected serialized version %d" % (path, ver))
        p = 20
        z = d.index(0, p)
        self.unity_version = d[p:z].decode("latin1")
        p = (z + 1 + 3) & ~3
        self.platform, = struct.unpack_from("<i", d, p)
        p += 4
        self.enable_type_tree = d[p]
        p += 4
        self.type_count, = struct.unpack_from("<i", d, p)
        p += 4
        object_count, = struct.unpack_from("<i", d, p)
        p += 4
        self.objects = {}
        self.order = []
        for _ in range(object_count):
            pid, bstart, bsize, tidx, cls = struct.unpack_from("<iIIIi", d, p)
            p += 20
            if pid in self.objects:
                raise ValueError("%s: duplicate file id %d" % (path, pid))
            self.objects[pid] = (bstart, bsize, cls, tidx)
            self.order.append(pid)
        try:
            self.externals, _ = self._read_externals(p)
        except (struct.error, ValueError):
            # mainData carries a different dependency table; it has no
            # static-batched geometry, so an empty external table is fine.
            self.externals = []

    def _cstring(self, p):
        z = self.d.index(0, p)
        return self.d[p:z].decode("latin1"), z + 1

    def _read_externals(self, p):
        # Unity 4.x (format 9) layout, derived from level1/level2/level60:
        #   count i32
        #   per entry: temp_empty c-string (always ""), guid 16 bytes,
        #              type i32, path c-string (no length prefix, no padding)
        d = self.d
        n, = struct.unpack_from("<i", d, p)
        p += 4
        if n < 0 or n > 512:
            raise ValueError("bad external count %d" % n)
        out = []
        for _ in range(n):
            _temp, p = self._cstring(p)
            guid = d[p:p + 16].hex()
            p += 16
            typ, = struct.unpack_from("<i", d, p)
            p += 4
            path, p = self._cstring(p)
            out.append({"path": path, "guid": guid, "type": typ})
        return out, p

    def raw(self, pid):
        bstart, bsize, _cls, _tidx = self.objects[pid]
        off = self.data_offset + bstart
        return self.d[off:off + bsize]

    def class_id(self, pid):
        return self.objects[pid][2]


# ---------------------------------------------------------------- primitives

def read_string(b, o):
    ln, = struct.unpack_from("<i", b, o)
    o += 4
    if ln < 0 or o + ln > len(b):
        raise ValueError("bad string length %d at %d" % (ln, o - 4))
    s = b[o:o + ln].decode("utf-8", "replace")
    return s, (o + ln + 3) & ~3


def read_pptr(b, o):
    fid, pid = struct.unpack_from("<ii", b, o)
    return (fid, pid), o + 8


def parse_gameobject(b):
    n, = struct.unpack_from("<i", b, 0)
    if n < 0 or n > 64:
        raise ValueError("bad component count %d" % n)
    comps = [struct.unpack_from("<iii", b, 4 + 12 * i) for i in range(n)]
    o = 4 + 12 * n
    layer, = struct.unpack_from("<i", b, o)
    o += 4
    name, o = read_string(b, o)
    return {"components": comps, "layer": layer, "name": name}


def parse_transform(b):
    go, o = read_pptr(b, 0)
    rot = struct.unpack_from("<4f", b, o)
    o += 16
    pos = struct.unpack_from("<3f", b, o)
    o += 12
    scl = struct.unpack_from("<3f", b, o)
    o += 12
    nch, = struct.unpack_from("<i", b, o)
    o += 4
    if nch < 0 or o + 8 * nch + 8 > len(b):
        raise ValueError("bad child count %d" % nch)
    children = [struct.unpack_from("<ii", b, o + 8 * i) for i in range(nch)]
    o += 8 * nch
    father = struct.unpack_from("<ii", b, o)
    return {"go": go, "rotation": rot, "position": pos, "scale": scl,
            "children": children, "father": father}


def parse_meshrenderer(b):
    go, o = read_pptr(b, 0)
    enabled, cast_shadows, receive_shadows, lightmap_index = struct.unpack_from("<BBBB", b, o)
    o += 4
    tiling = struct.unpack_from("<4f", b, o)
    o += 16
    mc, = struct.unpack_from("<i", b, o)
    o += 4
    if mc < 0 or o + 8 * mc > len(b):
        raise ValueError("bad material count %d" % mc)
    materials = [struct.unpack_from("<ii", b, o + 8 * i) for i in range(mc)]
    o += 8 * mc
    sc, = struct.unpack_from("<i", b, o)
    o += 4
    if sc < 0 or o + 4 * sc > len(b):
        raise ValueError("bad subset count %d" % sc)
    subsets = list(struct.unpack_from("<%di" % sc, b, o)) if sc else []
    o += 4 * sc
    batch_root = struct.unpack_from("<ii", b, o)
    o += 8
    use_light_probes = b[o]
    o += 4
    light_probe_anchor = struct.unpack_from("<ii", b, o)
    o += 8
    scale_in_lightmap, = struct.unpack_from("<f", b, o)
    o += 4
    sorting_layer_id, = struct.unpack_from("<i", b, o)
    o += 4
    if o != len(b):
        raise ValueError("meshrenderer trailing %d bytes (size %d)" % (len(b) - o, len(b)))
    return {"go": go, "enabled": enabled, "castShadows": cast_shadows,
            "receiveShadows": receive_shadows, "lightmapIndex": lightmap_index,
            "lightmapTilingOffset": tiling, "materials": materials,
            "subsets": subsets, "staticBatchRoot": batch_root,
            "useLightProbes": use_light_probes,
            "lightProbeAnchor": light_probe_anchor,
            "scaleInLightmap": scale_in_lightmap, "sortingLayerID": sorting_layer_id}


def parse_meshfilter(b):
    go, o = read_pptr(b, 0)
    mesh, o = read_pptr(b, o)
    return {"go": go, "mesh": mesh}


# ---------------------------------------------------------------------- mesh

# Unity vertex channel format -> bytes per component.
_CHANNEL_COMPONENT_SIZE = {0: 4, 1: 2, 2: 4, 3: 4, 4: 4, 5: 4, 6: 2, 7: 1, 8: 4, 9: 4, 10: 8}


def parse_mesh(b):
    o = 0
    name, o = read_string(b, o)
    nsub, = struct.unpack_from("<i", b, o)
    o += 4
    if nsub < 0 or nsub > 4096 or o + 44 * nsub > len(b):
        raise ValueError("bad submesh count %d" % nsub)
    submeshes = []
    for _ in range(nsub):
        first_byte, index_count, topology, first_vertex, vertex_count = struct.unpack_from("<IIiII", b, o)
        aabb = struct.unpack_from("<6f", b, o + 20)
        o += 44
        submeshes.append({"firstByte": first_byte, "indexCount": index_count,
                          "topology": topology, "firstVertex": first_vertex,
                          "vertexCount": vertex_count, "localAABB": aabb})
    o += 36  # bind pose (empty), bone hashes (empty), root bone hash, flags
    ib_len, = struct.unpack_from("<i", b, o)
    o += 4
    if ib_len < 0 or o + ib_len > len(b):
        raise ValueError("bad index buffer length %d" % ib_len)
    index_buffer = b[o:o + ib_len]
    o += ib_len
    o = (o + 3) & ~3  # byte arrays are 4-byte aligned in the file
    index_format, = struct.unpack_from("<i", b, o)
    o += 4
    current_channels, = struct.unpack_from("<i", b, o)
    o += 4
    vertex_count, = struct.unpack_from("<i", b, o)
    o += 4
    nchan, = struct.unpack_from("<i", b, o)
    o += 4
    if nchan < 0 or nchan > 16 or o + 4 * nchan > len(b):
        raise ValueError("bad channel count %d" % nchan)
    channels = []
    for _ in range(nchan):
        stream, offset, fmt, dim = struct.unpack_from("<BBBB", b, o)
        o += 4
        channels.append({"stream": stream, "offset": offset, "format": fmt, "dimension": dim})
    nstream, = struct.unpack_from("<i", b, o)
    o += 4
    if nstream < 0 or nstream > 4 or o + 12 * nstream > len(b):
        raise ValueError("bad stream count %d" % nstream)
    streams = []
    for _ in range(nstream):
        mask, soff, stride = struct.unpack_from("<III", b, o)
        o += 12
        streams.append({"channelMask": mask, "offset": soff, "stride": stride})
    data_size, = struct.unpack_from("<i", b, o)
    o += 4
    if data_size < 0 or o + data_size > len(b):
        raise ValueError("bad vertex data size %d (at %d of %d)" % (data_size, o, len(b)))
    vertex_data = b[o:o + data_size]
    o += data_size
    return {"name": name, "submeshes": submeshes, "indexBuffer": index_buffer,
            "indexFormat": index_format, "currentChannels": current_channels,
            "vertexCount": vertex_count, "channels": channels, "streams": streams,
            "vertexData": vertex_data, "trailing": len(b) - o}


def parse_mesh_or_none(b):
    try:
        return parse_mesh(b)
    except Exception:
        return None


# ------------------------------------------------------------------- helpers

class AssetSet:
    """Lazy cache of SerializedFile per path, plus cross-file PPtr resolution."""

    def __init__(self, data_dir):
        self.data_dir = data_dir
        self.files = {}

    def open(self, path):
        path = os.path.abspath(path)
        f = self.files.get(path)
        if f is None:
            f = SerializedFile(path)
            self.files[path] = f
        return f

    def open_by_name(self, name):
        p = os.path.join(self.data_dir, name)
        if not os.path.exists(p):
            # "library/unity default resources" ships as a plain file in Data
            p = os.path.join(self.data_dir, os.path.basename(name))
        return self.open(p)

    def resolve(self, sf, pptr):
        """Return (SerializedFile, pathID) for a PPtr, or (None, 0)."""
        fid, pid = pptr
        if pid == 0:
            return None, 0
        if fid == 0:
            if pid not in sf.objects:
                return None, 0
            return sf, pid
        if fid < 0 or fid > len(sf.externals):
            return None, 0
        name = sf.externals[fid - 1]["path"]
        if not name:
            return None, 0
        try:
            target = self.open_by_name(name)
        except FileNotFoundError:
            return None, 0
        if pid not in target.objects:
            return None, 0
        return target, pid
