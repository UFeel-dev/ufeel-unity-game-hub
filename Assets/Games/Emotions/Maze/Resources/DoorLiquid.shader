Shader "GameHub/DoorLiquid"
{
    Properties
    {
        _Color ("Color", Color) = (1, 0.84, 0.25, 0.85)
        _Level ("Level", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Level;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 local : TEXCOORD0;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.local = input.positionOS.xyz + 0.5;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float t = _Time.y;
                float wave = sin(input.local.x * 9.4 + t * 2.1) * 0.012 + sin(input.local.x * 19.5 - t * 3.3) * 0.006;
                float surface = _Level + wave * smoothstep(0.0, 0.05, _Level) * (1.0 - smoothstep(0.95, 1.0, _Level));
                clip(surface - input.local.y);
                float depth = saturate((surface - input.local.y) / 0.03);
                half3 body = _Color.rgb * lerp(0.8, 1.0, input.local.y / max(surface, 0.001));
                half3 rim = lerp(_Color.rgb, half3(1, 1, 1), 0.45);
                return half4(lerp(rim, body, depth), _Color.a);
            }
            ENDHLSL
        }
    }
}
