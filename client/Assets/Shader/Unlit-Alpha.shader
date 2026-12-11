// Rebuilt from APK evidence: tools/shader-extract/shader_39_Unlit-Alpha.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (Unity 4.7 built-in Unlit/Transparent)
Shader "Unlit/Transparent" {
Properties {
 _MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
}
SubShader {
 
 LOD 100
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
  Pass {
    Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
    ZWrite Off
    Blend SrcAlpha OneMinusSrcAlpha



  CGPROGRAM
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
  ENDCG
 }

}

}