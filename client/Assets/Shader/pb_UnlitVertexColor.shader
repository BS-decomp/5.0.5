// Rebuilt from APK evidence: tools/shader-extract/shader_13_pb_UnlitVertexColor.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (ProBuilder 4 family)
Shader "ProBuilder/UnlitVertexColor" {
SubShader {
 
 Tags { "QUEUE"="AlphaTest" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
  Pass {
    Tags { "QUEUE"="AlphaTest" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
    Cull Off
    Blend SrcAlpha OneMinusSrcAlpha
    AlphaTest Greater 0.25



  CGPROGRAM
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
  ENDCG
 }

}

}