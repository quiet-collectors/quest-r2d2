Shader "StarWars/TransitionPlane"
{
    Properties
    {
        _MainTex ("Previous frame", 2D) = "white" {}
        _AlphaTex ("Wipe mask", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _AlphaTex;
            float4 _AlphaTex_ST;
            fixed4 _Color;
            struct Varyings { float4 pos : SV_POSITION; float2 wipe : TEXCOORD0; float2 frame : TEXCOORD1; };
            Varyings vert(appdata_full v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.wipe = TRANSFORM_TEX(v.texcoord.xy, _AlphaTex);
                o.frame = v.texcoord1.xy;
                return o;
            }
            fixed4 frag(Varyings i) : SV_Target
            {
                fixed4 frame = tex2D(_MainTex, i.frame) * _Color;
                frame.a *= tex2D(_AlphaTex, i.wipe).a;
                return frame;
            }
            ENDCG
        }
    }
}
