// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: URP Cull-Front inverted Snowglobe Dome interior shader with swappable _BaseMap panorama slot, winter gradient fallback, and runtime AI _TintColor hook.
Shader "SnowglobeAscent/SnowglobeDomeInterior"
{
    Properties
    {
        [MainTexture] _BaseMap ("Panorama Texture (Drop Poly Haven Here)", 2D) = "white" {}
        _TextureBlend ("Panorama Texture Blend", Range(0, 1)) = 0.82
        _TintColor ("Runtime Atmosphere Tint", Color) = (1, 1, 1, 1)
        _ZenithColor ("Winter Sky Zenith", Color) = (0.14, 0.28, 0.52, 1)
        _HorizonColor ("Winter Sky Horizon", Color) = (0.76, 0.88, 0.98, 1)
        _GroundColor ("Winter Ground Mist", Color) = (0.58, 0.72, 0.86, 1)
        _Exposure ("Brightness", Range(0.4, 2.0)) = 1.05
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Background+10" }
        Cull Front
        ZWrite On

        Pass
        {
            Name "SnowglobeInteriorPass"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 dirOS : TEXCOORD1;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half _TextureBlend;
                half4 _TintColor;
                half4 _ZenithColor;
                half4 _HorizonColor;
                half4 _GroundColor;
                half _Exposure;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.dirOS = normalize(IN.positionOS.xyz);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float y = IN.dirOS.y;
                half3 grad = (y >= 0.0)
                    ? lerp(_HorizonColor.rgb, _ZenithColor.rgb, pow(saturate(y), 0.55))
                    : lerp(_HorizonColor.rgb, _GroundColor.rgb, saturate(-y * 2.2));

                // Equirectangular UV for clean seamless 360-degree panorama
                float3 d = normalize(IN.dirOS);
                float u = atan2(d.x, d.z) / (2.0 * PI) + 0.5;
                float v = asin(clamp(d.y, -1.0, 1.0)) / PI + 0.5;
                half3 texCol = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, float2(u, v)).rgb;

                half3 combined = lerp(grad, texCol, _TextureBlend);
                combined *= _TintColor.rgb * _Exposure;
                return half4(combined, 1.0);
            }
            ENDHLSL
        }
    }
}
