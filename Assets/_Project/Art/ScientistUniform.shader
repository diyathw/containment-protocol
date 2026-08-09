Shader "Containment Protocol/Scientist Uniform"
{
    Properties
    {
        _BaseMap ("Skin Texture", 2D) = "white" {}
        _SkinTint ("Skin Tint", Color) = (1, 1, 1, 1)
        _CoatColor ("Uniform Color", Color) = (0.82, 0.9, 0.94, 1)
        _PantsColor ("Pants Color", Color) = (0.035, 0.055, 0.08, 1)
        _MinHeight ("Mesh Minimum Height", Float) = -0.1
        _MaxHeight ("Mesh Maximum Height", Float) = 1.9
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _ADDITIONAL_LIGHTS

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float height01 : TEXCOORD3;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _SkinTint;
                half4 _CoatColor;
                half4 _PantsColor;
                float _MinHeight;
                float _MaxHeight;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs positionInputs = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionHCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.height01 = saturate((input.positionOS.y - _MinHeight) / max(0.001, _MaxHeight - _MinHeight));
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 skin = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _SkinTint.rgb;
                half coatMask = smoothstep(0.3, 0.36, input.height01) * (1.0 - smoothstep(0.75, 0.8, input.height01));
                half skinMask = smoothstep(0.76, 0.82, input.height01);
                half3 baseColor = lerp(_PantsColor.rgb, _CoatColor.rgb, coatMask);
                baseColor = lerp(baseColor, skin, skinMask);

                half3 normalWS = normalize(input.normalWS);
                half3 lighting = SampleSH(normalWS) * 0.55;
                Light mainLight = GetMainLight();
                lighting += mainLight.color * saturate(dot(normalWS, mainLight.direction)) * mainLight.distanceAttenuation;

                #if defined(_ADDITIONAL_LIGHTS)
                uint lightCount = GetAdditionalLightsCount();
                for (uint lightIndex = 0u; lightIndex < lightCount; ++lightIndex)
                {
                    Light light = GetAdditionalLight(lightIndex, input.positionWS);
                    lighting += light.color * saturate(dot(normalWS, light.direction)) * light.distanceAttenuation * 0.7;
                }
                #endif

                return half4(baseColor * max(lighting, half3(0.16, 0.18, 0.22)), 1.0);
            }
            ENDHLSL
        }
    }
}
