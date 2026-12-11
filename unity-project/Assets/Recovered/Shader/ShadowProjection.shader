Shader "FX/Projector Multiply"
{
    Properties
    {
        _ShadowTex ("Cookie", 2D) = "gray" {}
        _FalloffTex ("Falloff", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off
            Offset -1, -1
            ColorMask RGB
            Blend DstColor Zero
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            sampler2D _ShadowTex, _FalloffTex;
            float4x4 unity_Projector, unity_ProjectorClip;
            struct Varyings
            {
                float4 position : SV_POSITION;
                float4 cookie : TEXCOORD0;
                float4 falloff : TEXCOORD1;
                UNITY_FOG_COORDS(2)
            };
            Varyings vert(float4 vertex : POSITION)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(vertex);
                o.cookie = mul(unity_Projector, vertex);
                o.falloff = mul(unity_ProjectorClip, vertex);
                UNITY_TRANSFER_FOG(o, o.position);
                return o;
            }
            fixed4 frag(Varyings i) : SV_Target
            {
                fixed4 cookie = tex2Dproj(_ShadowTex, UNITY_PROJ_COORD(i.cookie));
                fixed4 falloff = tex2Dproj(_FalloffTex, UNITY_PROJ_COORD(i.falloff));
                fixed alpha = (1 - cookie.a) * falloff.a;
                clip(alpha - (1.0 / 65536.0));
                fixed4 result = fixed4(lerp(fixed3(1,1,1), cookie.rgb, falloff.a), alpha);
                UNITY_APPLY_FOG_COLOR(i.fogCoord, result, fixed4(1,1,1,1));
                return result;
            }
            ENDCG
        }
    }
}
