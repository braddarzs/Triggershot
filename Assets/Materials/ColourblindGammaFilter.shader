Shader "Hidden/ColourblindGammaFilter"
{
    Properties
    {
        _Intensity ("Colourblind Intensity", Range(0, 1)) = 1
        _Mode ("Colourblind Mode", Float) = 0
        _Gamma ("Gamma", Range(0.5, 2.5)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            Name "Colourblind Gamma Filter"

            ZTest Always
            ZWrite Off
            Cull Off

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _Intensity;
            float _Mode;
            float _Gamma;

            float3 ApplyColourMatrix(float3 col, float3x3 m)
            {
                return mul(m, col);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float4 col = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, input.texcoord);

                float3 original = col.rgb;
                float3 filtered = original;

                // Mode 0 = Off
                // Mode 1 = Protanopia
                // Mode 2 = Deuteranopia
                // Mode 3 = Tritanopia

                float3x3 protanopia = float3x3(
                    0.567, 0.433, 0.000,
                    0.558, 0.442, 0.000,
                    0.000, 0.242, 0.758
                );

                float3x3 deuteranopia = float3x3(
                    0.625, 0.375, 0.000,
                    0.700, 0.300, 0.000,
                    0.000, 0.300, 0.700
                );

                float3x3 tritanopia = float3x3(
                    0.950, 0.050, 0.000,
                    0.000, 0.433, 0.567,
                    0.000, 0.475, 0.525
                );

                if (_Mode == 1)
                {
                    filtered = ApplyColourMatrix(original, protanopia);
                }
                else if (_Mode == 2)
                {
                    filtered = ApplyColourMatrix(original, deuteranopia);
                }
                else if (_Mode == 3)
                {
                    filtered = ApplyColourMatrix(original, tritanopia);
                }

                col.rgb = lerp(original, filtered, _Intensity);

                col.rgb = pow(saturate(col.rgb), 1.0 / max(_Gamma, 0.001));

                return col;
            }

            ENDHLSL
        }
    }
}