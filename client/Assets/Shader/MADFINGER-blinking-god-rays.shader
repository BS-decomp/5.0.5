// Rebuilt from APK evidence: tools/shader-extract/shader_03_MADFINGER-blinking-god-rays.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (MADFINGER family, no public source)
Shader "MADFINGER/Transparent/Blinking GodRays" {
Properties {
 _MainTex ("Base texture", 2D) = "white" {}
 _FadeOutDistNear ("Near fadeout dist", Float) = 10
 _FadeOutDistFar ("Far fadeout dist", Float) = 10000
 _Multiplier ("Color multiplier", Float) = 1
 _Bias ("Bias", Float) = 0
 _TimeOnDuration ("ON duration", Float) = 0.5
 _TimeOffDuration ("OFF duration", Float) = 0.5
 _BlinkingTimeOffsScale ("Blinking time offset scale (seconds)", Float) = 5
 _SizeGrowStartDist ("Size grow start dist", Float) = 5
 _SizeGrowEndDist ("Size grow end dist", Float) = 50
 _MaxGrowSize ("Max grow size", Float) = 2.5
 _NoiseAmount ("Noise amount (when zero, pulse wave is used)", Range(0,0.5)) = 0
 _Color ("Color", Color) = (1,1,1,1)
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
  float _Bias;
  float _TimeOnDuration;
  float _TimeOffDuration;
  float _BlinkingTimeOffsScale;
  float _SizeGrowStartDist;
  float _SizeGrowEndDist;
  float _MaxGrowSize;
  float _NoiseAmount;
  float4 _Color;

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
      float3 nrm = normalize(v.normal);
      float t = _Time.y + _BlinkingTimeOffsScale * v.color.z;

      float3 viewPos = mul(UNITY_MATRIX_MV, v.vertex).xyz;
      float dist = sqrt(dot(viewPos, viewPos));
      float fadeNear = clamp(dist / _FadeOutDistNear, 0.0, 1.0);
      float fadeFar = 1.0 - clamp(max(dist - _FadeOutDistFar, 0.0) * 0.2, 0.0, 1.0);

      float cycle = _TimeOnDuration + _TimeOffDuration;
      float phase = t / cycle;
      float inCycle = frac(abs(phase)) * cycle;
      inCycle = (phase >= 0.0) ? inCycle : -inCycle;
      float rise = clamp(inCycle / (_TimeOnDuration * 0.25), 0.0, 1.0);
      float edge = _TimeOnDuration * 0.75;
      float fall = clamp((inCycle - edge) / (_TimeOnDuration - edge), 0.0, 1.0);
      float blink = (rise * (rise * (3.0 - 2.0 * rise)))
                  * (1.0 - (fall * (fall * (3.0 - 2.0 * fall))));

      float noisePhase = t * (6.28319 / _TimeOnDuration);
      float noise = _NoiseAmount * (sin(noisePhase) * ((0.5 * cos(noisePhase * 0.6366 + 56.7272)) + 0.5))
                  + (1.0 - _NoiseAmount);

      float grow = min(max(dist - _SizeGrowStartDist, 0.0) / _SizeGrowEndDist, 1.0);
      float brightness = (_NoiseAmount < 0.01) ? blink : noise;

      float4 mdlPos;
      mdlPos.w = v.vertex.w;
      mdlPos.xyz = v.vertex.xyz + ((grow * grow) * _MaxGrowSize * v.color.w) * nrm;

      float near4 = fadeNear * fadeNear;
      near4 = near4 * near4;
      fixed4 col = (near4 * (fadeFar * fadeFar)) * _Color * _Multiplier * (brightness + _Bias);

      o.pos = UnityObjectToClipPos(mdlPos);
      o.uv = v.texcoord.xy;
      o.color = col;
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