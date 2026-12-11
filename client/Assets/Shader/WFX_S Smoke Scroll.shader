// Rebuilt from APK evidence: tools/shader-extract/shader_44_WFX_S_Smoke_Scroll.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (WFX 4 family, Asset Store asset)
Shader "WFX/Scroll/Smoke" {
Properties {
 _TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
 _MainTex ("Texture", 2D) = "white" {}
 _ScrollSpeed ("Scroll Speed", Float) = 2
}
SubShader {
 
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
  Pass {
    Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
    ZWrite Off
    Cull Off
    Fog {
     Color (0.5,0.5,0.5,0.5)
    }
    Blend DstColor SrcAlpha



  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile_particles
  #include "UnityCG.cginc"

  sampler2D _MainTex;
  float4 _MainTex_ST;
  UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
  float _ScrollSpeed;
  float _InvFade;
  fixed4 _TintColor;

  struct appdata {
      float4 vertex : POSITION;
      float4 color : COLOR;
      float2 texcoord : TEXCOORD0;
  };
  struct v2f {
      float4 pos : SV_POSITION;
      fixed4 color : COLOR;
      float2 uv : TEXCOORD0;
      float4 projPos : TEXCOORD1;
  };

  float scroll_offset ()
  {
      float t = _Time.x * _ScrollSpeed;
      float f = frac(abs(t));
      return (t >= 0.0) ? f : -f;
  }

  v2f vert (appdata v)
  {
      v2f o;
      o.pos = UnityObjectToClipPos(v.vertex);
      o.color = v.color;
      o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
      o.projPos = ComputeScreenPos(o.pos);
      COMPUTE_EYEDEPTH(o.projPos.z);
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
      fixed mask = tex2D(_MainTex, i.uv).a * i.color.a;
      float2 uv2 = i.uv;
      uv2.y -= scroll_offset();
      fixed4 tex;
      tex.rgb = tex2D(_MainTex, uv2).rgb * (i.color.rgb * _TintColor.rgb);
      tex.a = mask;
      return lerp(fixed4(0.5, 0.5, 0.5, 0.5), tex, mask);
  }
  ENDCG
 }

}

}