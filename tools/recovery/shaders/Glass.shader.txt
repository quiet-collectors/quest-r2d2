Shader "Glass"
{
    Properties
    {
        _ycoor ("XTex", Range(-20,20)) = 20
        _xcoor ("YTex", Range(-20,20)) = 10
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
            float _xcoor, _ycoor;
            struct Vertex { float4 position : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings vert(Vertex v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.position);
                // Translation of the original projected-coordinate calculation.
                float ix = rcp(_xcoor);
                float iy = rcp(_ycoor);
                o.uv.x = v.uv.x + (o.position.x + v.position.y) * ix * iy;
                o.uv.y = v.uv.y + o.position.y * o.position.x * ix * ix * iy;
                return o;
            }
            fixed4 frag(Varyings i) : SV_Target { return tex2D(_MainTex, i.uv) * _Color; }
            ENDCG
        }
    }
}
