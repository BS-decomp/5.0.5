// Rebuilt from APK evidence: tools/shader-extract/shader_09_Mobile-VertexLit.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 5.0.5 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL + UnityCG helpers (Unity 4.7 built-in family)
Shader "Mobile/VertexLit" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
}
SubShader {
 
 LOD 80
 Tags { "RenderType"="Opaque" }
  Pass {
    Tags { "LIGHTMODE"="Vertex" "RenderType"="Opaque" }
    Lighting On
    Material {
     Ambient (1,1,1,1)
     Diffuse (1,1,1,1)
    }
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"

  struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 texcoord : TEXCOORD0; };
  struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 light : TEXCOORD1; };

  sampler2D _MainTex;
  float4 _MainTex_ST;

  v2f vert (appdata v)
  {
      v2f o;
      o.pos = UnityObjectToClipPos(v.vertex);
      o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
      o.light = ShadeVertexLightsFull(v.vertex, v.normal, 4, false);
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
      fixed4 c = tex2D(_MainTex, i.uv);
      c.rgb *= i.light;
      return c;
  }
  ENDCG
    SetTexture [_MainTex] { combine texture * primary double, texture alpha * primary alpha }

 }

  Pass {
    Tags { "LIGHTMODE"="VertexLM" "RenderType"="Opaque" }
    BindChannels {
     Bind "vertex", Vertex
     Bind "normal", Normal
     Bind "texcoord1", TexCoord0
     Bind "texcoord", TexCoord1
    }
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"

  struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 texcoord : TEXCOORD0; float2 texcoord1 : TEXCOORD1; };
  struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float2 uvlm : TEXCOORD1; float3 light : TEXCOORD2; };

  sampler2D _MainTex;
  float4 _MainTex_ST;

  v2f vert (appdata v)
  {
      v2f o;
      o.pos = UnityObjectToClipPos(v.vertex);
      o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
      o.uvlm = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
      o.light = ShadeVertexLightsFull(v.vertex, v.normal, 4, false);
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
      // `combine texture * previous double` on the lightmap: DecodeLightmap carries the
      // LDR / RGBM x2 (and x8 for RGBM) that the fixed-function combine did on 4.7
      fixed4 c = tex2D(_MainTex, i.uv);
      c.rgb *= DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uvlm));
      return c;
  }
  ENDCG
    SetTexture [unity_Lightmap] { Matrix [unity_LightmapMatrix] combine texture }
    SetTexture [_MainTex] { combine texture * previous double, texture alpha * primary alpha }

 }

  Pass {
    Tags { "LIGHTMODE"="VertexLMRGBM" "RenderType"="Opaque" }
    BindChannels {
     Bind "vertex", Vertex
     Bind "normal", Normal
     Bind "texcoord1", TexCoord0
     Bind "texcoord", TexCoord1
    }
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"

  struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 texcoord : TEXCOORD0; float2 texcoord1 : TEXCOORD1; };
  struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float2 uvlm : TEXCOORD1; float3 light : TEXCOORD2; };

  sampler2D _MainTex;
  float4 _MainTex_ST;

  v2f vert (appdata v)
  {
      v2f o;
      o.pos = UnityObjectToClipPos(v.vertex);
      o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
      o.uvlm = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
      o.light = ShadeVertexLightsFull(v.vertex, v.normal, 4, false);
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
      // `combine texture * previous double` on the lightmap: DecodeLightmap carries the
      // LDR / RGBM x2 (and x8 for RGBM) that the fixed-function combine did on 4.7
      fixed4 c = tex2D(_MainTex, i.uv);
      c.rgb *= DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uvlm));
      return c;
  }
  ENDCG
    SetTexture [unity_Lightmap] { Matrix [unity_LightmapMatrix] combine texture * texture alpha double }
    SetTexture [_MainTex] { combine texture * previous quad, texture alpha * primary alpha }

 }

  Pass {
    Name "SHADOWCASTER"
    Tags { "LIGHTMODE"="SHADOWCASTER" "SHADOWSUPPORT"="true" "RenderType"="Opaque" }
    Cull Off
    Fog { Mode Off }
    Offset 1, 1



  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"

  struct appdata { float4 vertex : POSITION; };
  struct v2f { float4 pos : SV_POSITION; };

  v2f vert (appdata v)
  {
      v2f o;
      float4 pos = UnityObjectToClipPos(v.vertex);
      float4 shadow = float4(pos.xyw, pos.z);
      shadow.z = pos.z + unity_LightShadowBias.x;
      shadow.z = lerp(shadow.z, max(shadow.z, -pos.w), unity_LightShadowBias.y);
      o.pos = shadow;
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
      return fixed4(0.0, 0.0, 0.0, 0.0);
  }
  ENDCG
 }

  Pass {
    Name "SHADOWCOLLECTOR"
    Tags { "LIGHTMODE"="SHADOWCOLLECTOR" "RenderType"="Opaque" }
    Fog { Mode Off }



  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"

  sampler2D _ShadowMapTexture;

  struct appdata { float4 vertex : POSITION; };
  struct v2f {
      float4 pos : SV_POSITION;
      float3 shadow0 : TEXCOORD0;
      float3 shadow1 : TEXCOORD1;
      float3 shadow2 : TEXCOORD2;
      float3 shadow3 : TEXCOORD3;
      float4 viewPos : TEXCOORD4;
  };

  v2f vert (appdata v)
  {
      v2f o;
      float4 worldPos = mul(unity_ObjectToWorld, v.vertex);
      float4 viewPos;
      viewPos.xyz = worldPos.xyz;
      viewPos.w = -mul(UNITY_MATRIX_MV, v.vertex).z;
      o.pos = UnityObjectToClipPos(v.vertex);
      o.shadow0 = mul(unity_WorldToShadow[0], worldPos).xyz;
      o.shadow1 = mul(unity_WorldToShadow[1], worldPos).xyz;
      o.shadow2 = mul(unity_WorldToShadow[2], worldPos).xyz;
      o.shadow3 = mul(unity_WorldToShadow[3], worldPos).xyz;
      o.viewPos = viewPos;
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
      float4 zNear = float4(i.viewPos.w >= _LightSplitsNear);
      float4 zFar = float4(i.viewPos.w < _LightSplitsFar);
      float4 z = zNear * zFar;
      float fade = saturate(i.viewPos.w * _LightShadowData.z + _LightShadowData.w);
      float4 shadowUV;
      shadowUV.w = 1.0;
      shadowUV.xyz = i.shadow0 * z.x + i.shadow1 * z.y + i.shadow2 * z.z + i.shadow3 * z.w;
      float depth = tex2D(_ShadowMapTexture, shadowUV.xy).x;
      float shadow = (depth < shadowUV.z) ? _LightShadowData.x : 1.0;
      return fixed4(saturate(shadow * fade), 0.0, 0.0, 0.0);
  }
  ENDCG
 }

}

}