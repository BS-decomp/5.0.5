// Rebuilt from APK evidence: tools/shader-extract/shader_10_Mobile-VertexLit-OnlyDirectionalLights.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL + UnityCG helpers (Unity 4.7 built-in family)
Shader "Mobile/VertexLit (Only Directional Lights)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
}
SubShader {
 
 LOD 80
 Tags { "RenderType"="Opaque" }
  Pass {
    Name "FORWARD"
    Tags { "LIGHTMODE"="ForwardBase" "SHADOWSUPPORT"="true" "RenderType"="Opaque" }



  CGPROGRAM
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
  ENDCG
 }

}

Fallback "Mobile/VertexLit"
}