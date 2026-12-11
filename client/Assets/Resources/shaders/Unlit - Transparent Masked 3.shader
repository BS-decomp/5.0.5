// Rebuilt from APK evidence: tools/shader-extract/shader_34_Unlit_-_Transparent_Masked_3.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (NGUI 3.x family; no source in repo, upstream not taken)
Shader "Hidden/Unlit/Transparent Masked 3" {
Properties {
 _MainTex ("Base (RGB), Alpha (A)", 2D) = "black" {}
 _Mask ("Alpha (A)", 2D) = "white" {}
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
    ColorMask RGB
    Offset -1, -1



  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"

  struct appdata_t {
      float4 vertex : POSITION;
      float4 color : COLOR;
      float2 texcoord : TEXCOORD0;
      float2 texcoord1 : TEXCOORD1;
  };

  struct v2f {
      float4 pos : SV_POSITION;
      fixed4 color : COLOR;
      float2 uv : TEXCOORD0;
      float2 uvmask : TEXCOORD1;
      float4 clip01 : TEXCOORD2;
      float2 clip2 : TEXCOORD3;
  };

  sampler2D _MainTex;
  sampler2D _Mask;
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
      o.uvmask = v.texcoord1.xy;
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
      fixed4 col = tex2D(_MainTex, i.uv) * i.color;
      col.a *= clipF;
      col.a *= tex2D(_Mask, i.uvmask).a;
      return col;
  }
  ENDCG
 }

}

SubShader {
 
 LOD 100
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
  Pass {
    Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
    ZWrite Off
    Cull Off
    Fog { Mode Off }
    Blend SrcAlpha OneMinusSrcAlpha
    ColorMask RGB
    ColorMaterial AmbientAndDiffuse
    SetTexture [_MainTex] { combine texture * primary }

 }

}

}