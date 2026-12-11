// Unity built-in shader source. Copyright (c) 2016 Unity Technologies. MIT license (see license.txt)
Shader "QuestR2D2/Builtins/Self-Illumin/Diffuse" {
Properties {
    _Color ("Main Color", Color) = (1,1,1,1)
    _MainTex ("Base (RGB)", 2D) = "white" {}
    _BumpMap ("Illumin (A)", 2D) = "white" {}
    _Emission ("Emission (Lightmapper)", Float) = 1.0
}
SubShader {
    Tags { "RenderType"="Opaque" }
    LOD 200
    // The authored Lobby map camera requests VertexLit. Surface shaders
    // generate Forward and Deferred passes but no pass for this light mode.
    Pass {
        Name "PROJECTOR_VERTEX"
        Tags { "LightMode" = "Vertex" }
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "UnityCG.cginc"

        sampler2D _MainTex, _BumpMap;
        float4 _MainTex_ST, _BumpMap_ST;
        fixed4 _Color;

        struct board_v2f {
            float4 position : SV_POSITION;
            float2 uv : TEXCOORD0;
            float2 maskUV : TEXCOORD1;
        };
        board_v2f vert(appdata_base input) {
            board_v2f output;
            output.position = UnityObjectToClipPos(input.vertex);
            output.uv = TRANSFORM_TEX(input.texcoord, _MainTex);
            output.maskUV = TRANSFORM_TEX(input.texcoord, _BumpMap);
            return output;
        }
        fixed4 frag(board_v2f input) : SV_Target {
            fixed4 grid = tex2D(_MainTex, input.uv);
            return fixed4(grid.rgb * tex2D(_BumpMap, input.maskUV).a, grid.a * _Color.a);
        }
        ENDCG
    }


CGPROGRAM
#pragma surface surf Lambert

sampler2D _MainTex;
sampler2D _BumpMap;
fixed4 _Color;
fixed _Emission;

struct Input {
    float2 uv_MainTex;
    float2 uv_BumpMap;
};

void surf (Input IN, inout SurfaceOutput o) {
    fixed4 tex = tex2D(_MainTex, IN.uv_MainTex);
    fixed4 c = tex * _Color;
    o.Albedo = c.rgb;
    o.Emission = tex.rgb * tex2D(_BumpMap, IN.uv_BumpMap).a;
#if defined (UNITY_PASS_META)
    o.Emission *= _Emission.rrr;
#endif
    o.Alpha = c.a;
}
ENDCG
}
FallBack "Legacy Shaders/Self-Illumin/VertexLit"
CustomEditor "LegacyIlluminShaderGUI"
}
