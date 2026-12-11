// Rebuilt from APK evidence: tools/shader-extract/shader_26_Unlit_-_Transparent_Colored_-Packed-_-TextureClip.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (NGUI 3.x family; no source in repo, upstream not taken)
Shader "Unlit/Transparent Colored (Packed) (TextureClip)" {
Properties {
 _MainTex ("Base (RGB), Alpha (A)", 2D) = "black" {}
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

  };

  struct v2f {
      float4 pos : SV_POSITION;
      fixed4 color : COLOR;
      float2 uv : TEXCOORD0;
      float2 clipuv : TEXCOORD1;
  };

  sampler2D _MainTex;
  sampler2D _ClipTex;
  float4 _ClipRange0;
  float4 _MainTex_ST;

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
      o.clipuv = (v.vertex.xy * _MainTex_ST.xy + _MainTex_ST.zw) * 0.5 + 0.5;
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
  float clipA = tex2D(_ClipTex, i.clipuv).a;
      fixed4 mask = tex2D(_MainTex, i.uv);
      fixed4 sel = saturate(ceil(i.color - 0.5));
      fixed4 dec = saturate((sel * 0.51 - i.color) / -0.49);
      fixed4 col;
      col.rgb = dec.rgb;
      col.a = dec.a;
      col.a *= clipA;
      mask *= sel;
      col.a *= mask.x + mask.y + mask.z + mask.w;
      return col;
  }
  ENDCG
 }

}

Fallback Off
}