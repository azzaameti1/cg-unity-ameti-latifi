Shader "Custom/BlinnPhong"
{
    // Our own Blinn-Phong lighting model, lit by the Sun as a point in the world.
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.16, 0.39, 0.78, 1)
        _BaseMap ("Base Map", 2D) = "white" {}
        _SunPosition ("Sun Position (world)", Vector) = (0, 0, 0, 0)
        _LightColor ("Sun Light Color", Color) = (1, 0.9, 0.75, 1)
        _Ambient ("Ambient Strength", Range(0, 1)) = 0.08
        _SpecColor ("Specular Color", Color) = (1, 1, 1, 1)
        _Shininess ("Shininess", Range(2, 256)) = 64
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _BaseMap_ST;
                float4 _SunPosition;
                float4 _LightColor;
                float4 _SpecColor;
                float _Ambient;
                float _Shininess;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;   // object space
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION; // clip space
                float3 positionWS : TEXCOORD0;   // world space
                float3 normalWS   : TEXCOORD1;
                float2 uv         : TEXCOORD2;
            };

            // Vertex shader: Model -> View -> Projection
            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }

            // Fragment shader: runs once per pixel
            half4 frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);                           // surface normal
                float3 L = normalize(_SunPosition.xyz - input.positionWS);      // towards the light
                float3 V = normalize(GetWorldSpaceViewDir(input.positionWS));   // towards the camera
                float3 H = normalize(L + V);                                    // halfway vector

                float3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;

                // 1. Ambient: a little light everywhere
                float3 ambient = _Ambient * albedo;

                // 2. Diffuse (Lambert): brightest where the surface faces the light
                float NdotL = saturate(dot(N, L));
                float3 diffuse = albedo * _LightColor.rgb * NdotL;

                // 3. Specular (Blinn-Phong): highlight where N is close to H
                float NdotH = saturate(dot(N, H));
                float3 specular = _SpecColor.rgb * _LightColor.rgb * pow(NdotH, _Shininess) * step(0.0001, NdotL);

                return half4(ambient + diffuse + specular, 1);
            }
            ENDHLSL
        }

        // Reused from URP so the object still casts shadows and writes depth
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}
