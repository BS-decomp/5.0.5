// Rebuilt from APK evidence: tools/shader-extract/shader_24_Unlit_-_Text_3.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (NGUI 3.x family; no source in repo, upstream not taken)
Shader "Hidden/Unlit/Text 3" {
Properties {
 _MainTex ("Alpha (A)", 2D) = "white" {}
}
SubShader {
 
 LOD 200
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
  Pass {
    Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
    ZWrite Off
    Cull Off
    Fog { Mode Off }
    Blend SrcAlpha OneMinusSrcAlpha
    Offset -1, -1



  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"

  struct appdata_t {
      float4 vertex : POSITION;
      float4 color : COLOR;
      float2 texcoord : TEXCOORD0;

  };

  struct v2f {
      float4 pos : SV_POSITION;
      fixed4 color : COLOR;
      float2 uv : TEXCOORD0;
      float4 clip01 : TEXCOORD1;
      float2 clip2 : TEXCOORD2;
  };

  sampler2D _MainTex;
  float4 _ClipRange0;
  float4 _ClipArgs0;
  float4 _ClipRange1;
  float4 _ClipArgs1;
  float4 _ClipRange2;
  float4 _ClipArgs2;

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
      o.uv = v.texcoord.xy;
      o.clip01.xy = v.vertex.xy * _ClipRange0.zw + _ClipRange0.xy;
      float2 r1;
      r1.x = v.vertex.x * _ClipArgs1.w - v.vertex.y * _ClipArgs1.z;
      r1.y = v.vertex.x * _ClipArgs1.z + v.vertex.y * _ClipArgs1.w;
      o.clip01.zw = r1 * _ClipRange1.zw + _ClipRange1.xy;
      float2 r2;
      r2.x = v.vertex.x * _ClipArgs2.w - v.vertex.y * _ClipArgs2.z;
      r2.y = v.vertex.x * _ClipArgs2.z + v.vertex.y * _ClipArgs2.w;
      o.clip2 = r2 * _ClipRange2.zw + _ClipRange2.xy;
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
  float clipF = min(min(ngui_clip(i.clip01.xy, _ClipArgs0), ngui_clip(i.clip01.zw, _ClipArgs1)), ngui_clip(i.clip2, _ClipArgs2));
      fixed4 col;
      col.rgb = i.color.rgb;
      col.a = i.color.a * tex2D(_MainTex, i.uv).a;
      col.a *= clipF;
      return col;
  }
  ENDCG
 }

}

Fallback "Unlit/Text"
}