Shader "FX/Diamond"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _ReflectTex ("Reflection Texture", Cube) = "" {}
        _RefractTex ("Refraction Texture", Cube) = "" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        CGINCLUDE
        #include "UnityCG.cginc"
        samplerCUBE _ReflectTex, _RefractTex;
        fixed4 _Color;
        struct Varyings { float4 position : SV_POSITION; float3 ray : TEXCOORD0; UNITY_FOG_COORDS(1) };
        Varyings vert(appdata_base input)
        {
            Varyings o;
            o.position = UnityObjectToClipPos(input.vertex);
            float3 view = UnityWorldSpaceViewDir(mul(unity_ObjectToWorld, input.vertex).xyz);
            o.ray = reflect(-normalize(view), normalize(UnityObjectToWorldNormal(input.normal)));
            UNITY_TRANSFER_FOG(o, o.position);
            return o;
        }
        fixed4 backFace(Varyings i) : SV_Target
        {
            fixed4 reflection = texCUBE(_ReflectTex, i.ray);
            fixed4 refraction = texCUBE(_RefractTex, i.ray) * _Color;
            fixed4 result = fixed4(refraction.rgb, saturate(reflection.a - 0.5));
            UNITY_APPLY_FOG(i.fogCoord, result);
            return result;
        }
        fixed4 frontFace(Varyings i) : SV_Target
        {
            fixed4 reflection = texCUBE(_ReflectTex, i.ray);
            fixed4 refraction = texCUBE(_RefractTex, i.ray) * _Color;
            fixed4 result = fixed4(saturate(reflection.rgb + refraction.rgb),
                                   saturate(refraction.a + reflection.a - 0.5));
            UNITY_APPLY_FOG_COLOR(i.fogCoord, result, fixed4(0,0,0,0));
            return result;
        }
        ENDCG
        Pass
        {
            Offset -1, -1
            Cull Front
            ZWrite Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment backFace
            #pragma multi_compile_fog
            ENDCG
        }
        Pass
        {
            ZWrite On
            Blend One One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frontFace
            #pragma multi_compile_fog
            ENDCG
        }
    }
}
