Shader "Hidden/ColorDepth"
{
    SubShader
    {
        Pass
        {
            ZTest Always ZWrite Off Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _Levels;
            float _Dither;

            float4 Frag(Varyings input) : SV_Target
            {
                float4 col = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_PointClamp, input.texcoord);

                // 4x4 Bayer matrix
                const float bayer[16] = { 0,8,2,10, 12,4,14,6, 3,11,1,9, 15,7,13,5 };
                uint2 p = uint2(input.positionCS.xy) % 4;
                float offset = ((bayer[p.y * 4 + p.x] + 0.5) / 16.0 - 0.5) * _Dither;

                // Quantize in gamma space so dark tones band evenly
                float3 c = LinearToSRGB(saturate(col.rgb));
                c = saturate(floor(c * _Levels.rgb + 0.5 + offset) / _Levels.rgb);
                return float4(SRGBToLinear(c), col.a);
            }
            ENDHLSL
        }
    }
}