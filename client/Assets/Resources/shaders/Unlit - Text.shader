// Rebuilt from APK evidence: tools/shader-extract/shader_20_Unlit_-_Text.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (NGUI 3.x family; no source in repo, upstream not taken)
Shader "Unlit/Text" {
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

  };

  sampler2D _MainTex;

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

      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
  fixed4 col;
      col.rgb = i.color.rgb;
      col.a = i.color.a * tex2D(_MainTex, i.uv).a;
      return col;
  }
  ENDCG
 }

}

SubShader {
 
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
  Pass {
    Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
    BindChannels {
     Bind "vertex", Vertex
     Bind "color", Color
     Bind "texcoord", TexCoord
    }
    ZTest Always
    ZWrite Off
    Cull Off
    Fog { Mode Off }
    Blend SrcAlpha OneMinusSrcAlpha
    SetTexture [_MainTex] { combine primary, texture alpha }

 }

}

}