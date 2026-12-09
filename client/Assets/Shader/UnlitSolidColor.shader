// Rebuilt from APK evidence: tools/shader-extract/shader_40_UnlitSolidColor.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (ProBuilder 4 family)
Shader "ProBuilder/Unlit Solid Color" {
Properties {
 _Color ("Color Tint", Color) = (1,1,1,1)
}
SubShader {
 
 Tags { "IGNOREPROJECTOR"="true" "RenderType"="Geometry" }
  Pass {
    Tags { "IGNOREPROJECTOR"="true" "RenderType"="Geometry" }
    Blend SrcAlpha OneMinusSrcAlpha
    AlphaTest Greater 0.25



  CGPROGRAM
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
  ENDCG
 }

}

}