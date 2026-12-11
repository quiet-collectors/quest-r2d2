Shader "QuestR2D2/Builtins/Hidden/Shadow-ScreenBlur"
{
    Properties { _MainTex ("Base", 2D) = "white" {} }
    SubShader
    {
        Pass
        {
            ZTest Always Cull Off ZWrite Off
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _BlurOffsets0, _BlurOffsets1, _BlurOffsets2, _BlurOffsets3;
            float4 _BlurOffsets4, _BlurOffsets5, _BlurOffsets6, _BlurOffsets7;
            float2 tap(float2 uv, float2 offset, float centerDepth)
            {
                float4 sampleValue = tex2D(_MainTex, uv + offset * centerDepth * centerDepth);
                float depthDelta = centerDepth - (sampleValue.b + sampleValue.a / 255.0);
                return sampleValue.rg * saturate(0.00100040 - depthDelta * depthDelta);
            }
            float4 frag(v2f_img i) : SV_Target
            {
                float4 center = tex2D(_MainTex, i.uv);
                float depth = center.b + center.a / 255.0;
                float2 sum = center.rg * 0.00100040;
                sum += tap(i.uv, _BlurOffsets0.xy, depth) + tap(i.uv, _BlurOffsets1.xy, depth);
                sum += tap(i.uv, _BlurOffsets2.xy, depth) + tap(i.uv, _BlurOffsets3.xy, depth);
                sum += tap(i.uv, _BlurOffsets4.xy, depth) + tap(i.uv, _BlurOffsets5.xy, depth);
                sum += tap(i.uv, _BlurOffsets6.xy, depth) + tap(i.uv, _BlurOffsets7.xy, depth);
                return sum.r / max(sum.g, 1e-8);
            }
            ENDCG
        }
    }
}
