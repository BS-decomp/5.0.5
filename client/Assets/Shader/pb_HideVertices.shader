// Rebuilt from APK evidence: tools/shader-extract/shader_12_pb_HideVertices.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (ProBuilder 4 family)
Shader "Hidden/ProBuilder/HideVertices" {
SubShader {
 
 Tags { "IGNOREPROJECTOR"="true" "RenderType"="Geometry" }
  Pass {
    Tags { "IGNOREPROJECTOR"="true" "RenderType"="Geometry" }



  CGPROGRAM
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
  ENDCG
 }

}

}