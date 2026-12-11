#!/usr/bin/env python3
"""Rebuild the 38 AssetRipper placeholder shaders from the APK evidence.

Source of truth is tools/shader-extract/: shader_NN_*.txt holds the exact ShaderLab
text of the 5.0.5 APK (declared name, properties with types and defaults, subshader
LOD/tags, per-pass render state, SetTexture chains) plus the compiled GLSL that Unity
4.7 produced. This tool copies that text verbatim and replaces only the compiled
program blocks with hand-written CG that reproduces the GLSL behaviour on 2021.3.

Properties, render state and pass layout are therefore never retyped by hand: they are
lifted from the evidence, so `tools/compare_shaders.py --gate` can prove it.

Usage:
  python3 tools/rebuild_shaders.py --out /tmp/rebuilt [--only 25,9] [--check]
"""
import argparse
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from extract_shader_texts import parse_shader, compare_parsed  # noqa: E402


def find_block(text, brace):
    """text[brace] == '{'; return (inner_start, inner_end, after_close)."""
    depth = 0
    i = brace
    in_str = False
    while i < len(text):
        c = text[i]
        if in_str:
            if c == '\\':
                i += 2
                continue
            if c == '"':
                in_str = False
        elif c == '"':
            in_str = True
        elif c == '{':
            depth += 1
        elif c == '}':
            depth -= 1
            if depth == 0:
                return brace + 1, i, i + 1
        i += 1
    raise ValueError('unbalanced braces')


def drop_programs(body):
    """Remove `Program "vp" { ... }` blocks, keep render state and SetTexture text."""
    out = []
    i = 0
    pat = re.compile(r'\bProgram\s+"[^"]*"\s*\{')
    while True:
        m = pat.search(body, i)
        if not m:
            out.append(body[i:])
            break
        out.append(body[i:m.start()])
        _s, _e, i = find_block(body, m.end() - 1)
    return ''.join(out)


def indent(text, prefix='  '):
    lines = text.strip('\n').split('\n')
    return '\n'.join(prefix + ln if ln.strip() else '' for ln in lines)


def rebuild(text, codes):
    """codes: flat list of CG source (or None) in document pass order."""
    m = re.search(r'\bShader\s+"[^"]*"\s*\{', text)
    if not m:
        raise ValueError('no Shader block')
    s, e, _end = find_block(text, m.end() - 1)
    body = text[s:e]
    out = [text[:s]]
    si = 0
    pi = 0
    i = 0
    pat = re.compile(r'\b(Properties|SubShader|Fallback|CustomEditor)\b')
    while True:
        mm = pat.search(body, i)
        if not mm:
            out.append(body[i:])
            break
        out.append(body[i:mm.start()])
        kw = mm.group(1)
        j = mm.end()
        while j < len(body) and body[j].isspace():
            j += 1
        if kw == 'Properties' and j < len(body) and body[j] == '{':
            _ps, pe, end = find_block(body, j)
            out.append(body[mm.start():end])
            i = end
            continue
        if kw == 'SubShader' and j < len(body) and body[j] == '{':
            ss, se, end = find_block(body, j)
            sub_body = body[ss:se]
            out.append('SubShader {\n')
            k = 0
            ppat = re.compile(r'\bPass\s*\{')
            while True:
                pm = ppat.search(sub_body, k)
                if not pm:
                    out.append(sub_body[k:])
                    break
                out.append(sub_body[k:pm.start()])
                a, b, pend = find_block(sub_body, pm.end() - 1)
                state = drop_programs(sub_body[a:b])
                code = codes[pi] if pi < len(codes) else None
                out.append(' Pass {\n')
                if code:
                    # ShaderLab: once a pass starts a SetTexture chain the parser
                    # refuses a program block after it, so the program goes first.
                    m2 = re.search(r'^[ \t]*SetTexture\b', state, re.M)
                    if m2:
                        out.append(indent(state[:m2.start()]))
                        out.append('\n')
                        out.append(indent(code))
                        out.append('\n')
                        out.append(indent(state[m2.start():]))
                        out.append('\n')
                    else:
                        out.append(indent(state))
                        out.append('\n')
                        out.append(indent(code))
                        out.append('\n')
                else:
                    out.append(indent(state))
                    out.append('\n')
                out.append(' }\n')
                pi += 1
                k = pend
            out.append('}\n')
            si += 1
            i = end
            continue
        out.append(body[mm.start():j])
        i = j
    out.append(text[e:_end])
    out.append(text[_end:])
    return ''.join(out)

# --------------------------------------------------------------------------- NGUI

NGUI_HEAD = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"

struct appdata_t {
    float4 vertex : POSITION;
    float4 color : COLOR;
    float2 texcoord : TEXCOORD0;
    %(extra_attr)s
};

struct v2f {
    float4 pos : SV_POSITION;
    fixed4 color : COLOR;
    float2 uv : TEXCOORD0;
    %(extra_var)s
};

sampler2D _MainTex;
%(decl)s

float ngui_clip (float2 clipuv, float2 args)
{
    float2 v = (1.0 - abs(clipuv)) * args;
    return saturate(min(v.x, v.y));
}

v2f vert (appdata_t v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.color = v.color;
    %(uv_expr)s
    %(vert_clip)s
    return o;
}

fixed4 frag (v2f i) : SV_Target
{
%(frag_body)s
}
ENDCG"""


def ngui(kind, clips=0, tclip=False, tclip_st=False):
    """kind: colored|premultiplied|text|masked|packed.

    clips: number of soft clip rects (NGUI multi-panel variants "1"/"2"/"3").
    tclip: hard clip through _ClipTex; tclip_st: 26's variant, clip uv from _MainTex_ST.
    """
    decl = []
    extra_attr = ''
    extra_var = []
    vert_clip = []
    frag_pre = []
    frag_post = []

    if tclip:
        decl.append('sampler2D _ClipTex;')
        decl.append('float4 _ClipRange0;')
        if tclip_st:
            decl.append('float4 _MainTex_ST;')
            uv_expr = 'o.uv = v.texcoord.xy;'
            vert_clip = ['o.clipuv = (v.vertex.xy * _MainTex_ST.xy + _MainTex_ST.zw) * 0.5 + 0.5;']
        else:
            uv_expr = 'o.uv = v.texcoord.xy;'
            vert_clip = ['o.clipuv = v.vertex.xy * _ClipRange0.zw + _ClipRange0.xy;']
        extra_var.append('float2 clipuv : TEXCOORD1;')
        frag_pre.append('float clipA = tex2D(_ClipTex, i.clipuv).a;')
    elif kind == 'masked':
        extra_attr = 'float2 texcoord1 : TEXCOORD1;'
        extra_var.append('float2 uvmask : TEXCOORD1;')
        vert_clip.append('o.uvmask = v.texcoord1.xy;')
        decl.append('sampler2D _Mask;')
        uv_expr = 'o.uv = v.texcoord.xy;'
    else:
        uv_expr = 'o.uv = v.texcoord.xy;'

    if kind == 'packed' and not tclip:
        pass

    if clips:
        for n in range(clips):
            decl.append('float4 _ClipRange%d;' % n)
            decl.append('float4 _ClipArgs%d;' % n)
        base = 2 if kind == 'masked' else 1
        if clips == 1:
            extra_var.append('float2 clip0 : TEXCOORD%d;' % base)
        elif clips == 2:
            extra_var.append('float4 clip01 : TEXCOORD%d;' % base)
        else:
            extra_var.append('float4 clip01 : TEXCOORD%d;' % base)
            extra_var.append('float2 clip2 : TEXCOORD%d;' % (base + 1))
        # vertex: clip0 straight, clip1/clip2 rotated by _ClipArgsN.zw
        if clips == 1:
            vert_clip.append('o.clip0 = v.vertex.xy * _ClipRange0.zw + _ClipRange0.xy;')
        else:
            vert_clip.append('o.clip01.xy = v.vertex.xy * _ClipRange0.zw + _ClipRange0.xy;')
        if clips >= 2:
            vert_clip.append('float2 r1;')
            vert_clip.append('r1.x = v.vertex.x * _ClipArgs1.w - v.vertex.y * _ClipArgs1.z;')
            vert_clip.append('r1.y = v.vertex.x * _ClipArgs1.z + v.vertex.y * _ClipArgs1.w;')
            vert_clip.append('o.clip01.zw = r1 * _ClipRange1.zw + _ClipRange1.xy;')
        if clips == 3:
            vert_clip.append('float2 r2;')
            vert_clip.append('r2.x = v.vertex.x * _ClipArgs2.w - v.vertex.y * _ClipArgs2.z;')
            vert_clip.append('r2.y = v.vertex.x * _ClipArgs2.z + v.vertex.y * _ClipArgs2.w;')
            vert_clip.append('o.clip2 = r2 * _ClipRange2.zw + _ClipRange2.xy;')
        if clips == 1:
            frag_pre.append('float clipF = ngui_clip(i.clip0, _ClipArgs0);')
        elif clips == 2:
            frag_pre.append('float clipF = min(ngui_clip(i.clip01.xy, _ClipArgs0),'
                            ' ngui_clip(i.clip01.zw, _ClipArgs1));')
        else:
            frag_pre.append('float clipF = min(min(ngui_clip(i.clip01.xy, _ClipArgs0),'
                            ' ngui_clip(i.clip01.zw, _ClipArgs1)),'
                            ' ngui_clip(i.clip2, _ClipArgs2));')

    if kind == 'colored':
        frag_post.append('fixed4 col = tex2D(_MainTex, i.uv) * i.color;')
        if clips:
            frag_post.append('col.a *= clipF;')
    elif kind == 'premultiplied':
        frag_post.append('fixed4 col = tex2D(_MainTex, i.uv) * i.color;')
        if tclip:
            frag_post.append('col.a *= clipA;')
            frag_post.append('col.rgb = lerp(fixed3(0, 0, 0), col.rgb, clipA);')
        if clips:
            frag_post.append('col.a *= clipF;')
            frag_post.append('col.rgb = lerp(fixed3(0, 0, 0), col.rgb, clipF);')
    elif kind == 'text':
        frag_post.append('fixed4 col;')
        frag_post.append('col.rgb = i.color.rgb;')
        frag_post.append('col.a = i.color.a * tex2D(_MainTex, i.uv).a;')
        if tclip:
            frag_post.append('col.a *= clipA;')
        if clips:
            frag_post.append('col.a *= clipF;')
    elif kind == 'masked':
        frag_post.append('fixed4 col = tex2D(_MainTex, i.uv) * i.color;')
        if clips:
            frag_post.append('col.a *= clipF;')
        frag_post.append('col.a *= tex2D(_Mask, i.uvmask).a;')
    elif kind == 'packed':
        frag_post.append('fixed4 mask = tex2D(_MainTex, i.uv);')
        frag_post.append('fixed4 sel = saturate(ceil(i.color - 0.5));')
        frag_post.append('fixed4 dec = saturate((sel * 0.51 - i.color) / -0.49);')
        frag_post.append('fixed4 col;')
        frag_post.append('col.rgb = dec.rgb;')
        frag_post.append('col.a = dec.a;')
        if tclip:
            frag_post.append('col.a *= clipA;')
        if clips:
            frag_post.append('col.a *= clipF;')
        frag_post.append('mask *= sel;')
        frag_post.append('col.a *= mask.x + mask.y + mask.z + mask.w;')
    else:
        raise ValueError(kind)

    frag_post.append('return col;')

    src = NGUI_HEAD % dict(
        extra_attr=extra_attr,
        extra_var='\n    '.join(extra_var),
        decl='\n'.join(decl),
        uv_expr=uv_expr,
        vert_clip='\n    '.join(x for x in vert_clip if x),
        frag_body='\n    '.join(x for x in frag_pre + frag_post if x))
    src = re.sub(r'[ \t]+\n', '\n', src)
    src = re.sub(r'\n{3,}', '\n\n', src)
    return src

# --------------------------------------------------------------------------- code

NOOP_PASS = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct appdata { float4 vertex : POSITION; };
struct v2f { float4 pos : SV_POSITION; };
v2f vert (appdata v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    return o;
}
fixed4 frag (v2f i) : SV_Target
{
    // the APK pass carries no compiled program at all: it must draw nothing
    clip(-1.0);
    return fixed4(0, 0, 0, 0);
}
ENDCG"""

DIRTYLENS_NORMAL = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
struct v2f { float4 pos : SV_POSITION; float3 worldNormal : TEXCOORD0; };
v2f vert (appdata v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.worldNormal = UnityObjectToWorldNormal(v.normal);
    return o;
}
fixed4 frag (v2f i) : SV_Target
{
    float3 n = normalize(i.worldNormal);
    return fixed4(n * 0.5 + 0.5, 0.0);
}
ENDCG"""

PB_HIDE = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
struct appdata { float4 vertex : POSITION; };
struct v2f { float4 pos : SV_POSITION; };
v2f vert (appdata v)
{
    v2f o;
    o.pos = float4(0.0, 0.0, 0.0, 0.0);
    return o;
}
fixed4 frag (v2f i) : SV_Target
{
    return fixed4(0.0, 0.0, 0.0, 0.0);
}
ENDCG"""

PB_VCOL = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct appdata { float4 vertex : POSITION; float4 color : COLOR; };
struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; };
v2f vert (appdata v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.color = v.color;
    return o;
}
fixed4 frag (v2f i) : SV_Target
{
    return i.color;
}
ENDCG"""

UNLIT_SOLID = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct appdata { float4 vertex : POSITION; };
struct v2f { float4 pos : SV_POSITION; };
fixed4 _Color;
v2f vert (appdata v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    return o;
}
fixed4 frag (v2f i) : SV_Target
{
    return _Color;
}
ENDCG"""

UNLIT_ALPHA = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct appdata { float4 vertex : POSITION; float2 texcoord : TEXCOORD0; };
struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
sampler2D _MainTex;
float4 _MainTex_ST;
v2f vert (appdata v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
    return o;
}
fixed4 frag (v2f i) : SV_Target
{
    return tex2D(_MainTex, i.uv);
}
ENDCG"""

# ------------------------------------------------------------------- ProBuilder lit

DIFFUSE_VC_FWD = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fwdbase
#include "UnityCG.cginc"
#include "Lighting.cginc"
#include "AutoLight.cginc"

struct appdata {
    float4 vertex : POSITION;
    float4 color : COLOR;
    float3 normal : NORMAL;
    float4 texcoord : TEXCOORD0;
    float4 texcoord1 : TEXCOORD1;
};
struct v2f {
    float4 pos : SV_POSITION;
    float2 uv : TEXCOORD0;
    fixed4 color : COLOR;
    float3 worldNormal : TEXCOORD1;
    float3 shlight : TEXCOORD2;
    float2 uvlm : TEXCOORD3;
    LIGHTING_COORDS(4, 5)
};

sampler2D _MainTex;
float4 _MainTex_ST;

v2f vert (appdata v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
    o.color = v.color;
    o.worldNormal = UnityObjectToWorldNormal(v.normal);
    o.shlight = ShadeSH9(float4(o.worldNormal, 1.0));
    o.uvlm = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
    TRANSFER_VERTEX_TO_FRAGMENT(o);
    return o;
}

fixed4 frag (v2f i) : SV_Target
{
    fixed4 c = tex2D(_MainTex, i.uv) * i.color;
#ifdef LIGHTMAP_ON
    c.rgb *= DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uvlm));
    #ifdef SHADOWS_SCREEN
        c.rgb *= LIGHT_ATTENUATION(i);
    #endif
#else
    fixed atten = LIGHT_ATTENUATION(i);
    c.rgb = c.rgb * _LightColor0.rgb * (max(0.0, dot(i.worldNormal, _WorldSpaceLightPos0.xyz)) * atten)
          + c.rgb * i.shlight;
#endif
    c.a = 0.0;
    return c;
}
ENDCG"""

DIFFUSE_VC_ADD = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fwdadd
#include "UnityCG.cginc"
#include "Lighting.cginc"
#include "AutoLight.cginc"

struct appdata {
    float4 vertex : POSITION;
    float4 color : COLOR;
    float3 normal : NORMAL;
    float4 texcoord : TEXCOORD0;
};
struct v2f {
    float4 pos : SV_POSITION;
    float2 uv : TEXCOORD0;
    fixed4 color : COLOR;
    float3 worldNormal : TEXCOORD1;
    float3 worldPos : TEXCOORD2;
    LIGHTING_COORDS(3, 4)
};

sampler2D _MainTex;
float4 _MainTex_ST;

v2f vert (appdata v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
    o.color = v.color;
    o.worldNormal = UnityObjectToWorldNormal(v.normal);
    o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
    TRANSFER_VERTEX_TO_FRAGMENT(o);
    return o;
}

fixed4 frag (v2f i) : SV_Target
{
    fixed4 c = tex2D(_MainTex, i.uv) * i.color;
#ifdef DIRECTIONAL
    float3 lightDir = _WorldSpaceLightPos0.xyz;
#else
    float3 lightDir = normalize(_WorldSpaceLightPos0.xyz - i.worldPos);
#endif
    fixed atten = LIGHT_ATTENUATION(i);
    fixed4 res;
    res.xyz = c.xyz * _LightColor0.xyz * (max(0.0, dot(i.worldNormal, lightDir)) * atten);
    res.w = 0.0;
    return res;
}
ENDCG"""

DIFFUSE_VC_PREPASS_BASE = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"

struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
struct v2f { float4 pos : SV_POSITION; float3 worldNormal : TEXCOORD0; };

v2f vert (appdata v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.worldNormal = UnityObjectToWorldNormal(v.normal);
    return o;
}

fixed4 frag (v2f i) : SV_Target
{
    fixed4 res;
    res.xyz = i.worldNormal * 0.5 + 0.5;
    res.w = 0.0;
    return res;
}
ENDCG"""

DIFFUSE_VC_PREPASS_FINAL = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fwdbase
#include "UnityCG.cginc"
#include "Lighting.cginc"

struct appdata {
    float4 vertex : POSITION;
    float4 color : COLOR;
    float3 normal : NORMAL;
    float4 texcoord : TEXCOORD0;
    float4 texcoord1 : TEXCOORD1;
};
struct v2f {
    float4 pos : SV_POSITION;
    float2 uv : TEXCOORD0;
    fixed4 color : COLOR;
    float4 screenPos : TEXCOORD1;
    float3 shlight : TEXCOORD2;
    float2 uvlm : TEXCOORD3;
};

sampler2D _MainTex;
sampler2D _LightBuffer;
float4 _MainTex_ST;

v2f vert (appdata v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
    o.color = v.color;
    o.screenPos = ComputeScreenPos(o.pos);
    float3 worldNormal = UnityObjectToWorldNormal(v.normal);
    o.shlight = ShadeSH9(float4(worldNormal, 1.0));
    o.uvlm = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
    return o;
}

fixed4 frag (v2f i) : SV_Target
{
    fixed4 c = tex2D(_MainTex, i.uv) * i.color;
    float4 light = tex2Dproj(_LightBuffer, i.screenPos);
#ifdef LIGHTMAP_ON
    light += float4(DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uvlm)), 0.0);
#else
    light += float4(i.shlight, 0.0);
#endif
    light = max(light, 0.001);
    fixed4 res;
    res.xyz = c.xyz * light.xyz;
    res.w = 0.0;
    return res;
}
ENDCG"""

# ------------------------------------------------------------------ Mobile/VertexLit

MOBILE_VL_VERTEX = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"

struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 texcoord : TEXCOORD0; };
struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 light : TEXCOORD1; };

sampler2D _MainTex;
float4 _MainTex_ST;

v2f vert (appdata v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
    o.light = ShadeVertexLightsFull(v.vertex, v.normal, 4, false);
    return o;
}

fixed4 frag (v2f i) : SV_Target
{
    fixed4 c = tex2D(_MainTex, i.uv);
    c.rgb *= i.light;
    return c;
}
ENDCG"""

MOBILE_VL_LM = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"

struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 texcoord : TEXCOORD0; float2 texcoord1 : TEXCOORD1; };
struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float2 uvlm : TEXCOORD1; float3 light : TEXCOORD2; };

sampler2D _MainTex;
float4 _MainTex_ST;

v2f vert (appdata v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
    o.uvlm = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
    o.light = ShadeVertexLightsFull(v.vertex, v.normal, 4, false);
    return o;
}

fixed4 frag (v2f i) : SV_Target
{
    // `combine texture * previous double` on the lightmap: DecodeLightmap carries the
    // LDR / RGBM x2 (and x8 for RGBM) that the fixed-function combine did on 4.7
    fixed4 c = tex2D(_MainTex, i.uv);
    c.rgb *= DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uvlm));
    return c;
}
ENDCG"""

MOBILE_VL_SHADOWCASTER = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"

struct appdata { float4 vertex : POSITION; };
struct v2f { float4 pos : SV_POSITION; };

v2f vert (appdata v)
{
    v2f o;
    float4 pos = UnityObjectToClipPos(v.vertex);
    float4 shadow = float4(pos.xyw, pos.z);
    shadow.z = pos.z + unity_LightShadowBias.x;
    shadow.z = lerp(shadow.z, max(shadow.z, -pos.w), unity_LightShadowBias.y);
    o.pos = shadow;
    return o;
}

fixed4 frag (v2f i) : SV_Target
{
    return fixed4(0.0, 0.0, 0.0, 0.0);
}
ENDCG"""

MOBILE_VL_SHADOWCOLLECTOR = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"

sampler2D _ShadowMapTexture;

struct appdata { float4 vertex : POSITION; };
struct v2f {
    float4 pos : SV_POSITION;
    float3 shadow0 : TEXCOORD0;
    float3 shadow1 : TEXCOORD1;
    float3 shadow2 : TEXCOORD2;
    float3 shadow3 : TEXCOORD3;
    float4 viewPos : TEXCOORD4;
};

v2f vert (appdata v)
{
    v2f o;
    float4 worldPos = mul(unity_ObjectToWorld, v.vertex);
    float4 viewPos;
    viewPos.xyz = worldPos.xyz;
    viewPos.w = -mul(UNITY_MATRIX_MV, v.vertex).z;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.shadow0 = mul(unity_WorldToShadow[0], worldPos).xyz;
    o.shadow1 = mul(unity_WorldToShadow[1], worldPos).xyz;
    o.shadow2 = mul(unity_WorldToShadow[2], worldPos).xyz;
    o.shadow3 = mul(unity_WorldToShadow[3], worldPos).xyz;
    o.viewPos = viewPos;
    return o;
}

fixed4 frag (v2f i) : SV_Target
{
    float4 zNear = float4(i.viewPos.w >= _LightSplitsNear);
    float4 zFar = float4(i.viewPos.w < _LightSplitsFar);
    float4 z = zNear * zFar;
    float fade = saturate(i.viewPos.w * _LightShadowData.z + _LightShadowData.w);
    float4 shadowUV;
    shadowUV.w = 1.0;
    shadowUV.xyz = i.shadow0 * z.x + i.shadow1 * z.y + i.shadow2 * z.z + i.shadow3 * z.w;
    float depth = tex2D(_ShadowMapTexture, shadowUV.xy).x;
    float shadow = (depth < shadowUV.z) ? _LightShadowData.x : 1.0;
    return fixed4(saturate(shadow * fade), 0.0, 0.0, 0.0);
}
ENDCG"""

MOBILE_VL_DIRECTIONAL = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fwdbase
#include "UnityCG.cginc"
#include "Lighting.cginc"
#include "AutoLight.cginc"

struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 texcoord : TEXCOORD0; };
struct v2f {
    float4 pos : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 light : TEXCOORD1;
    LIGHTING_COORDS(2, 3)
};

sampler2D _MainTex;
float4 _MainTex_ST;

v2f vert (appdata v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
    float3 worldNormal = UnityObjectToWorldNormal(v.normal);
    float diff = max(0.0, dot(worldNormal, _WorldSpaceLightPos0.xyz));
    o.light = _LightColor0.rgb * diff + ShadeSH9(float4(worldNormal, 1.0));
    TRANSFER_VERTEX_TO_FRAGMENT(o);
    return o;
}

fixed4 frag (v2f i) : SV_Target
{
    fixed4 c = tex2D(_MainTex, i.uv);
    fixed4 res;
    res.xyz = c.xyz * i.light * LIGHT_ATTENUATION(i);
    res.w = 0.0;
    return res;
}
ENDCG"""

# ----------------------------------------------------------------------- particles

MADFINGER_BLINK = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"

sampler2D _MainTex;
float _FadeOutDistNear;
float _FadeOutDistFar;
float _Multiplier;
float _Bias;
float _TimeOnDuration;
float _TimeOffDuration;
float _BlinkingTimeOffsScale;
float _SizeGrowStartDist;
float _SizeGrowEndDist;
float _MaxGrowSize;
float _NoiseAmount;
float4 _Color;

struct appdata {
    float4 vertex : POSITION;
    float4 color : COLOR;
    float3 normal : NORMAL;
    float4 texcoord : TEXCOORD0;
};
struct v2f {
    float4 pos : SV_POSITION;
    float2 uv : TEXCOORD0;
    fixed4 color : TEXCOORD1;
};

v2f vert (appdata v)
{
    v2f o;
    float3 nrm = normalize(v.normal);
    float t = _Time.y + _BlinkingTimeOffsScale * v.color.z;

    float3 viewPos = mul(UNITY_MATRIX_MV, v.vertex).xyz;
    float dist = sqrt(dot(viewPos, viewPos));
    float fadeNear = clamp(dist / _FadeOutDistNear, 0.0, 1.0);
    float fadeFar = 1.0 - clamp(max(dist - _FadeOutDistFar, 0.0) * 0.2, 0.0, 1.0);

    float cycle = _TimeOnDuration + _TimeOffDuration;
    float phase = t / cycle;
    float inCycle = frac(abs(phase)) * cycle;
    inCycle = (phase >= 0.0) ? inCycle : -inCycle;
    float rise = clamp(inCycle / (_TimeOnDuration * 0.25), 0.0, 1.0);
    float edge = _TimeOnDuration * 0.75;
    float fall = clamp((inCycle - edge) / (_TimeOnDuration - edge), 0.0, 1.0);
    float blink = (rise * (rise * (3.0 - 2.0 * rise)))
                * (1.0 - (fall * (fall * (3.0 - 2.0 * fall))));

    float noisePhase = t * (6.28319 / _TimeOnDuration);
    float noise = _NoiseAmount * (sin(noisePhase) * ((0.5 * cos(noisePhase * 0.6366 + 56.7272)) + 0.5))
                + (1.0 - _NoiseAmount);

    float grow = min(max(dist - _SizeGrowStartDist, 0.0) / _SizeGrowEndDist, 1.0);
    float brightness = (_NoiseAmount < 0.01) ? blink : noise;

    float4 mdlPos;
    mdlPos.w = v.vertex.w;
    mdlPos.xyz = v.vertex.xyz + ((grow * grow) * _MaxGrowSize * v.color.w) * nrm;

    float near4 = fadeNear * fadeNear;
    near4 = near4 * near4;
    fixed4 col = (near4 * (fadeFar * fadeFar)) * _Color * _Multiplier * (brightness + _Bias);

    o.pos = UnityObjectToClipPos(mdlPos);
    o.uv = v.texcoord.xy;
    o.color = col;
    return o;
}

fixed4 frag (v2f i) : SV_Target
{
    return tex2D(_MainTex, i.uv) * i.color;
}
ENDCG"""

MADFINGER_GODRAYS = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"

sampler2D _MainTex;
float _FadeOutDistNear;
float _FadeOutDistFar;
float _Multiplier;
float _ContractionAmount;

struct appdata {
    float4 vertex : POSITION;
    float4 color : COLOR;
    float3 normal : NORMAL;
    float4 texcoord : TEXCOORD0;
};
struct v2f {
    float4 pos : SV_POSITION;
    float2 uv : TEXCOORD0;
    fixed4 color : TEXCOORD1;
};

v2f vert (appdata v)
{
    v2f o;
    float3 viewPos = mul(UNITY_MATRIX_MV, v.vertex).xyz;
    float dist = sqrt(dot(viewPos, viewPos));
    float fadeNear = clamp(dist / _FadeOutDistNear, 0.0, 1.0);
    float fadeFar = 1.0 - clamp(max(dist - _FadeOutDistFar, 0.0) * 0.2, 0.0, 1.0);
    float near4 = fadeNear * fadeNear;
    near4 = near4 * near4;
    float fade = near4 * (fadeFar * fadeFar);

    float4 vpos;
    vpos.w = v.vertex.w;
    vpos.xyz = v.vertex.xyz - ((normalize(v.normal) * clamp(1.0 - fade, 0.0, 1.0))
                               * v.color.w) * _ContractionAmount;

    o.pos = UnityObjectToClipPos(vpos);
    o.uv = v.texcoord.xy;
    o.color = (fade * v.color) * _Multiplier;
    return o;
}

fixed4 frag (v2f i) : SV_Target
{
    return tex2D(_MainTex, i.uv) * i.color;
}
ENDCG"""

WFX_HEAD = """CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_particles
#include "UnityCG.cginc"

sampler2D _MainTex;
float4 _MainTex_ST;
UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
float _ScrollSpeed;
float _InvFade;
fixed4 _TintColor;

struct appdata {
    float4 vertex : POSITION;
    float4 color : COLOR;
    float2 texcoord : TEXCOORD0;
};
struct v2f {
    float4 pos : SV_POSITION;
    fixed4 color : COLOR;
    float2 uv : TEXCOORD0;
    float4 projPos : TEXCOORD1;
};

float scroll_offset ()
{
    float t = _Time.x * _ScrollSpeed;
    float f = frac(abs(t));
    return (t >= 0.0) ? f : -f;
}

v2f vert (appdata v)
{
    v2f o;
    o.pos = UnityObjectToClipPos(v.vertex);
    o.color = v.color;
    o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
    o.projPos = ComputeScreenPos(o.pos);
    COMPUTE_EYEDEPTH(o.projPos.z);
    return o;
}
"""

WFX_SOFT = """
    fixed4 col = i.color;
#ifdef SOFTPARTICLES_ON
    float sceneZ = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.projPos)));
    col.a *= saturate(_InvFade * (sceneZ - i.projPos.z));
#endif
"""

WFX_ADD_SCROLL = WFX_HEAD + """
fixed4 frag (v2f i) : SV_Target
{""" + WFX_SOFT + """
    float2 uv2 = i.uv;
    uv2.y -= scroll_offset();
    fixed4 prev;
    prev.a = tex2D(_MainTex, i.uv).a * col.a;
    prev.rgb = prev.a * tex2D(_MainTex, uv2).rgb * col.rgb;
    return prev;
}
ENDCG"""

WFX_PARTICLE_ADD_A8 = WFX_HEAD + """
fixed4 frag (v2f i) : SV_Target
{""" + WFX_SOFT + """
    return ((2.0 * col) * _TintColor) * ((tex2D(_MainTex, i.uv).a * col.a) * 2.0);
}
ENDCG"""

WFX_MULTIPLY_SOFT = WFX_HEAD + """
fixed4 frag (v2f i) : SV_Target
{
    fixed mask = tex2D(_MainTex, i.uv).a * i.color.a;
    float2 uv2 = i.uv;
    uv2.y -= scroll_offset();
    fixed4 tex = tex2D(_MainTex, uv2);
    tex.rgb *= i.color.rgb * _TintColor.rgb;
    return lerp(fixed4(0.5, 0.5, 0.5, 0.5), tex, mask);
}
ENDCG"""

WFX_SMOKE_SCROLL = WFX_HEAD + """
fixed4 frag (v2f i) : SV_Target
{
    fixed mask = tex2D(_MainTex, i.uv).a * i.color.a;
    float2 uv2 = i.uv;
    uv2.y -= scroll_offset();
    fixed4 tex;
    tex.rgb = tex2D(_MainTex, uv2).rgb * (i.color.rgb * _TintColor.rgb);
    tex.a = mask;
    return lerp(fixed4(0.5, 0.5, 0.5, 0.5), tex, mask);
}
ENDCG"""

CODES = {
    1: [NOOP_PASS, DIRTYLENS_NORMAL, NOOP_PASS],
    2: [DIFFUSE_VC_FWD, DIFFUSE_VC_ADD, DIFFUSE_VC_PREPASS_BASE, DIFFUSE_VC_PREPASS_FINAL],
    3: [MADFINGER_BLINK],
    4: [MADFINGER_GODRAYS],
    9: [MOBILE_VL_VERTEX, MOBILE_VL_LM, MOBILE_VL_LM,
        MOBILE_VL_SHADOWCASTER, MOBILE_VL_SHADOWCOLLECTOR],
    10: [MOBILE_VL_DIRECTIONAL],
    12: [PB_HIDE],
    13: [PB_VCOL],
    15: [ngui('premultiplied'), None],
    16: [ngui('premultiplied', tclip=True)],
    17: [ngui('premultiplied', clips=1)],
    18: [ngui('premultiplied', clips=2)],
    19: [ngui('premultiplied', clips=3)],
    20: [ngui('text'), None],
    21: [ngui('text', tclip=True)],
    22: [ngui('text', clips=1)],
    23: [ngui('text', clips=2)],
    24: [ngui('text', clips=3)],
    25: [ngui('colored'), None],
    26: [ngui('packed', tclip=True, tclip_st=True)],
    27: [ngui('colored', tclip=True)],
    28: [ngui('colored', clips=1), None],
    29: [ngui('colored', clips=2), None],
    30: [ngui('colored', clips=3), None],
    31: [ngui('masked'), None],
    32: [ngui('masked', clips=1), None],
    33: [ngui('masked', clips=2), None],
    34: [ngui('masked', clips=3), None],
    35: [ngui('packed')],
    36: [ngui('packed', clips=1)],
    37: [ngui('packed', clips=2)],
    38: [ngui('packed', clips=3)],
    39: [UNLIT_ALPHA],
    40: [UNLIT_SOLID],
    41: [WFX_ADD_SCROLL, None, None],
    42: [WFX_MULTIPLY_SOFT],
    43: [WFX_PARTICLE_ADD_A8, None, None],
    44: [WFX_SMOKE_SCROLL],
}

# per-shader note that ends up in the header comment and in docs/shader-recovery.md
ORIGIN = {
    'ngui-unlit': 'own, from APK GLSL (NGUI 3.x family; no source in repo, upstream not taken)',
    'probuilder': 'own, from APK GLSL (ProBuilder 4 family)',
    'madfinger': 'own, from APK GLSL (MADFINGER family, no public source)',
    'wfx': 'own, from APK GLSL (WFX 4 family, Asset Store asset)',
    'unity47-mobile': 'own, from APK GLSL + UnityCG helpers (Unity 4.7 built-in family)',
    'unity47-unlit-alpha': 'own, from APK GLSL (Unity 4.7 built-in Unlit/Transparent)',
    'custom': 'own, from APK GLSL (DirtyLens HUD, asset name empty in APK)',
}

HEADER = ('// Rebuilt from APK evidence: tools/shader-extract/%s\n'
          '// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim\n'
          '// from the 5.0.5 Shader object; the program bodies are CG translations of the\n'
          '// compiled GLSL stored in the same file. Origin: %s\n')


def main(argv=None):
    ap = argparse.ArgumentParser()
    ap.add_argument('--extract', default=os.path.join(
        os.path.dirname(os.path.abspath(__file__)), 'shader-extract'))
    ap.add_argument('--inventory', default=None)
    ap.add_argument('--out', default=None, help='write the .shader files under this root')
    ap.add_argument('--only', default='')
    ap.add_argument('--check', action='store_true', help='compare rebuilt text with the APK parse')
    args = ap.parse_args(argv)

    inventory = args.inventory or os.path.join(args.extract, 'inventory.json')
    inv = json.load(open(inventory, encoding='utf-8'))
    only = {int(x) for x in args.only.split(',') if x.strip()}

    failures = 0
    rows = []
    for entry in inv['shaders']:
        idx = entry['index']
        if entry['projectStatus'] != 'placeholder' and not only:
            continue
        if only and idx not in only:
            continue
        if idx not in CODES:
            print('NO CODE for %d %s' % (idx, entry['name']))
            failures += 1
            continue
        meta = json.load(open(os.path.join(
            args.extract, os.path.basename(entry['file']).replace('.txt', '.meta.json')),
            encoding='utf-8'))
        apk_text = open(os.path.join(args.extract, entry['file']), encoding='latin-1').read()
        built = rebuild(apk_text, CODES[idx])
        built = HEADER % (entry['file'], ORIGIN[meta['family']]) + built

        drift = compare_parsed(parse_shader(apk_text), parse_shader(built))
        if drift:
            failures += 1
            print('DRIFT %d %s' % (idx, entry['name']))
            for d in drift:
                print('   ' + d)
        else:
            rows.append((idx, meta['declaredName'], meta['family'],
                         sum(1 for sh in meta['passState'] for _ in sh['passes'])))
        if args.out:
            path = os.path.join(args.out, entry['projectFile'])
            os.makedirs(os.path.dirname(path), exist_ok=True)
            with open(path, 'w', encoding='utf-8') as fh:
                fh.write(built)
    if args.check:
        print('%d rebuilt, %d drifted' % (len(rows), failures))
        for r in rows:
            print('  %2d %-50s %-22s passes=%d' % r)
    return 1 if failures else 0


if __name__ == '__main__':
    sys.exit(main())
