Shader "Custom/Atmosphere"
{
    // Transparent Fresnel rim glow around a planet, stronger on the side facing the Sun.
    Properties
    {
        _GlowColor ("Glow Color", Color) = (0.3, 0.6, 1, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 2.5
        _Intensity ("Intensity", Range(0, 5)) = 1.5
        _SunPosition ("Sun Position (world)", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Atmosphere"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha One   // additive: the glow is added on top of what is behind
            ZWrite Off           // see-through objects do not write depth
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _GlowColor;
                float4 _SunPosition;
                float _RimPower;
                float _Intensity;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                float3 V = normalize(GetWorldSpaceViewDir(input.positionWS));
                float3 L = normalize(_SunPosition.xyz - input.positionWS);

                // Fresnel: 0 when we look straight at the surface, 1 at the edge
                float fresnel = pow(1.0 - saturate(dot(N, V)), _RimPower);

                // Keep a faint glow on the night side
                float sunSide = saturate(dot(N, L) * 0.5 + 0.5);

                float alpha = saturate(fresnel * sunSide * _Intensity);
                return half4(_GlowColor.rgb, alpha);
            }
            ENDHLSL
        }
    }
}
