// Rebuilt from APK evidence: tools/shader-extract/shader_01_DirtyLens_01_ParticleMobile_HUD.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (DirtyLens HUD, asset name empty in APK)
Shader "DirtyLens_01_ParticleMobile_HUD" {
Properties {
 _FlareMultiplier ("_FlareMultiplier", Float) = 10
 _Flare ("_Flare", 2D) = "black" {}
 _DirtyLensTexture ("_DirtyLensTexture", 2D) = "black" {}
}
SubShader {
 
 Tags { "QUEUE"="Overlay" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
  Pass {
    Name "FORWARD"
    Tags { "LIGHTMODE"="ForwardBase" "SHADOWSUPPORT"="true" "QUEUE"="Overlay" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
    ZTest Always
    ZWrite Off
    Fog { Mode Off }
    Blend SrcAlpha OneMinusSrcColor



  CGPROGRAM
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
  ENDCG
 }

  Pass {
    Name "PREPASS"
    Tags { "LIGHTMODE"="PrePassBase" "QUEUE"="Overlay" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
    ZTest Always
    ZWrite Off
    Fog { Mode Off }
    Blend SrcAlpha OneMinusSrcColor



  CGPROGRAM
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
  ENDCG
 }

  Pass {
    Name "PREPASS"
    Tags { "LIGHTMODE"="PrePassFinal" "QUEUE"="Overlay" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
    ZTest Always
    ZWrite Off
    Fog { Mode Off }
    Blend SrcAlpha OneMinusSrcColor



  CGPROGRAM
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
  ENDCG
 }

}

}