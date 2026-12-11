Shader "LightsaberHalo"
{
    Properties
    {
        _Thickness ("Thickness", Range(-1,1)) = 0.05
        _Color ("Main Color", Color) = (1,1,1,1)
        _MainTex ("Base (RGB) Trans. (Alpha)", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" }
        ZWrite Off
        Blend SrcAlpha One
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _Color;
            float _Thickness;
            struct Vertex { float4 position : POSITION; float3 normal : NORMAL; };
            float4 vert(Vertex v) : SV_POSITION
            {
                v.position.xyz += v.normal * (3.0 * _Thickness);
                return UnityObjectToClipPos(v.position);
            }
            // The original program emits no texture coordinates.
            fixed4 frag() : SV_Target { return tex2D(_MainTex, float2(0, 0)) * _Color; }
            ENDCG
        }
    }
}
