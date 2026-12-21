// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: URP Fresnel exterior glass dome shader for the iconic Main Menu & Victory exterior Snowglobe silhouette.
Shader "SnowglobeAscent/SnowglobeGlassShell"
{
    Properties
    {
        _RimColor ("Glass Rim Highlight", Color) = (0.78, 0.94, 1.0, 1)
        _CoreTint ("Glass Interior Tint", Color) = (0.55, 0.80, 0.98, 1)
        _FresnelPower ("Fresnel Power", Range(1.0, 8.0)) = 3.2
        _BaseAlpha ("Center Alpha", Range(0.0, 0.35)) = 0.05
        _RimAlpha ("Rim Alpha", Range(0.1, 0.85)) = 0.42
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+50" }
        Cull Back
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "GlassShellPass"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 viewDirWS : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _RimColor;
                half4 _CoreTint;
                half _FresnelPower;
                half _BaseAlpha;
                half _RimAlpha;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 posWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionCS = TransformWorldToHClip(posWS);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = GetWorldSpaceViewDir(posWS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 n = normalize(IN.normalWS);
                float3 v = normalize(IN.viewDirWS);
                half fresnel = pow(1.0 - saturate(dot(n, v)), _FresnelPower);

                // Subtle top-left specular gleam for crystal sphere look
                float3 lightDir = normalize(float3(0.45, 0.78, -0.42));
                float3 halfVec = normalize(lightDir + v);
                half spec = pow(saturate(dot(n, halfVec)), 64.0) * 0.65;

                half3 col = lerp(_CoreTint.rgb, _RimColor.rgb, fresnel) + spec;
                half alpha = saturate(lerp(_BaseAlpha, _RimAlpha, fresnel) + spec * 0.45);
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
}
