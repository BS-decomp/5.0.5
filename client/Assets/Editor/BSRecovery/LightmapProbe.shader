Shader "Hidden/BSRecovery/LightmapProbe"
{
    Properties
    {
        _MainTex ("Lightmap", 2D) = "grey" {}
        _Texel ("Texel", Vector) = (0.5, 0.5, 0, 0)
        _Size ("Size", Float) = 1024
    }
    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _Texel;
            float _Size;

            float4 frag (v2f_img i) : SV_Target
            {
                float2 uv = _Texel.xy / _Size;
                return tex2Dlod(_MainTex, float4(uv, 0, 0));
            }
            ENDCG
        }
    }
    Fallback Off
}
