// Rebuilt from APK evidence: tools/shader-extract/shader_04_MADFINGER-god-rays.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (MADFINGER family, no public source)
Shader "MADFINGER/Transparent/GodRays" {
Properties {
 _MainTex ("Base texture", 2D) = "white" {}
 _FadeOutDistNear ("Near fadeout dist", Float) = 10
 _FadeOutDistFar ("Far fadeout dist", Float) = 10000
 _Multiplier ("Multiplier", Float) = 1
 _ContractionAmount ("Near contraction amount", Float) = 5
}
SubShader {
 
 LOD 100
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
  Pass {
    Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
    ZWrite Off
    Cull Off
    Fog {
     Color (0,0,0,0)
    }
    Blend One One



  CGPROGRAM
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
  ENDCG
 }

}

}