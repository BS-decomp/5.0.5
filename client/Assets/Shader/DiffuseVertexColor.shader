// Rebuilt from APK evidence: tools/shader-extract/shader_02_DiffuseVertexColor.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (ProBuilder 4 family)
Shader "ProBuilder/Diffuse Vertex Color" {
Properties {
 _MainTex ("Texture", 2D) = "white" {}
}
SubShader {
 
 Tags { "RenderType"="Opaque" }
  Pass {
    Name "FORWARD"
    Tags { "LIGHTMODE"="ForwardBase" "SHADOWSUPPORT"="true" "RenderType"="Opaque" }
    ColorMask RGB



  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile_fwdbase
  #include "UnityCG.cginc"
  #include "Lighting.cginc"
  #include "AutoLight.cginc"

  struct appdata {
      float4 vertex : POSITION;
      float4 color : COLOR;
      float3 normal : NORMAL;
      float4 texcoord : TEXCOORD0;
      float4 texcoord1 : TEXCOORD1;
  };
  struct v2f {
      float4 pos : SV_POSITION;
      float2 uv : TEXCOORD0;
      fixed4 color : COLOR;
      float3 worldNormal : TEXCOORD1;
      float3 shlight : TEXCOORD2;
      float2 uvlm : TEXCOORD3;
      LIGHTING_COORDS(4, 5)
  };

  sampler2D _MainTex;
  float4 _MainTex_ST;

  v2f vert (appdata v)
  {
      v2f o;
      o.pos = UnityObjectToClipPos(v.vertex);
      o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
      o.color = v.color;
      o.worldNormal = UnityObjectToWorldNormal(v.normal);
      o.shlight = ShadeSH9(float4(o.worldNormal, 1.0));
      o.uvlm = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
      TRANSFER_VERTEX_TO_FRAGMENT(o);
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
      fixed4 c = tex2D(_MainTex, i.uv) * i.color;
  #ifdef LIGHTMAP_ON
      c.rgb *= DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uvlm));
      #ifdef SHADOWS_SCREEN
          c.rgb *= LIGHT_ATTENUATION(i);
      #endif
  #else
      fixed atten = LIGHT_ATTENUATION(i);
      c.rgb = c.rgb * _LightColor0.rgb * (max(0.0, dot(i.worldNormal, _WorldSpaceLightPos0.xyz)) * atten)
            + c.rgb * i.shlight;
  #endif
      c.a = 0.0;
      return c;
  }
  ENDCG
 }

  Pass {
    Name "FORWARD"
    Tags { "LIGHTMODE"="ForwardAdd" "RenderType"="Opaque" }
    ZWrite Off
    Fog {
     Color (0,0,0,0)
    }
    Blend One One
    ColorMask RGB



  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile_fwdadd
  #include "UnityCG.cginc"
  #include "Lighting.cginc"
  #include "AutoLight.cginc"

  struct appdata {
      float4 vertex : POSITION;
      float4 color : COLOR;
      float3 normal : NORMAL;
      float4 texcoord : TEXCOORD0;
  };
  struct v2f {
      float4 pos : SV_POSITION;
      float2 uv : TEXCOORD0;
      fixed4 color : COLOR;
      float3 worldNormal : TEXCOORD1;
      float3 worldPos : TEXCOORD2;
      LIGHTING_COORDS(3, 4)
  };

  sampler2D _MainTex;
  float4 _MainTex_ST;

  v2f vert (appdata v)
  {
      v2f o;
      o.pos = UnityObjectToClipPos(v.vertex);
      o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
      o.color = v.color;
      o.worldNormal = UnityObjectToWorldNormal(v.normal);
      o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
      TRANSFER_VERTEX_TO_FRAGMENT(o);
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
      fixed4 c = tex2D(_MainTex, i.uv) * i.color;
  #ifdef DIRECTIONAL
      float3 lightDir = _WorldSpaceLightPos0.xyz;
  #else
      float3 lightDir = normalize(_WorldSpaceLightPos0.xyz - i.worldPos);
  #endif
      fixed atten = LIGHT_ATTENUATION(i);
      fixed4 res;
      res.xyz = c.xyz * _LightColor0.xyz * (max(0.0, dot(i.worldNormal, lightDir)) * atten);
      res.w = 0.0;
      return res;
  }
  ENDCG
 }

  Pass {
    Name "PREPASS"
    Tags { "LIGHTMODE"="PrePassBase" "RenderType"="Opaque" }
    Fog { Mode Off }
    ColorMask RGB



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
      fixed4 res;
      res.xyz = i.worldNormal * 0.5 + 0.5;
      res.w = 0.0;
      return res;
  }
  ENDCG
 }

  Pass {
    Name "PREPASS"
    Tags { "LIGHTMODE"="PrePassFinal" "RenderType"="Opaque" }
    ZWrite Off
    ColorMask RGB



  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile_fwdbase
  #include "UnityCG.cginc"
  #include "Lighting.cginc"

  struct appdata {
      float4 vertex : POSITION;
      float4 color : COLOR;
      float3 normal : NORMAL;
      float4 texcoord : TEXCOORD0;
      float4 texcoord1 : TEXCOORD1;
  };
  struct v2f {
      float4 pos : SV_POSITION;
      float2 uv : TEXCOORD0;
      fixed4 color : COLOR;
      float4 screenPos : TEXCOORD1;
      float3 shlight : TEXCOORD2;
      float2 uvlm : TEXCOORD3;
  };

  sampler2D _MainTex;
  sampler2D _LightBuffer;
  float4 _MainTex_ST;

  v2f vert (appdata v)
  {
      v2f o;
      o.pos = UnityObjectToClipPos(v.vertex);
      o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
      o.color = v.color;
      o.screenPos = ComputeScreenPos(o.pos);
      float3 worldNormal = UnityObjectToWorldNormal(v.normal);
      o.shlight = ShadeSH9(float4(worldNormal, 1.0));
      o.uvlm = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
      fixed4 c = tex2D(_MainTex, i.uv) * i.color;
      float4 light = tex2Dproj(_LightBuffer, i.screenPos);
  #ifdef LIGHTMAP_ON
      light += float4(DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uvlm)), 0.0);
  #else
      light += float4(i.shlight, 0.0);
  #endif
      light = max(light, 0.001);
      fixed4 res;
      res.xyz = c.xyz * light.xyz;
      res.w = 0.0;
      return res;
  }
  ENDCG
 }

}

Fallback "Mobile/VertexLit"
}