Shader "GameHub/DetailMesh"
{
    Properties
    {
        [MainTexture] _BaseMap("Base map", 2D) = "white" {}
        [MainColor] _BaseColor("Base color", Color) = (1, 1, 1, 1)
        [Normal] _BumpMap("Normal map", 2D) = "bump" {}
        _MaskMap("Mask map", 2D) = "white" {}
        _Cutoff("Alpha clip", Range(0, 1)) = 0.5
        _BumpScale("Normal scale", Float) = 1
        _OcclusionStrength("Occlusion", Range(0, 1)) = 0.5
        _Smoothness("Smoothness", Range(0, 1)) = 0.5
        _WindIntensity("Wind intensity", Float) = 0.1
        _WindSpeed("Wind speed", Float) = 5
        _WindWavelength("Wind wavelength", Float) = 10
        _WindYaw("Wind yaw", Float) = 180
        _WindDistance("Wind distance", Float) = 20
        _FadeStart("Fade start", Float) = 40
        _FadeEnd("Fade end", Float) = 80
    }

    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        TEXTURE2D(_BumpMap);
        SAMPLER(sampler_BumpMap);
        TEXTURE2D(_MaskMap);
        SAMPLER(sampler_MaskMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half _Cutoff;
            half _BumpScale;
            half _OcclusionStrength;
            half _Smoothness;
            float _WindIntensity;
            float _WindSpeed;
            float _WindWavelength;
            float _WindYaw;
            float _WindDistance;
            float _FadeStart;
            float _FadeEnd;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float4 tangentOS : TANGENT;
            float2 uv : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            float3 positionWS : TEXCOORD1;
            half3 normalWS : TEXCOORD2;
            half4 tangentWS : TEXCOORD3;
            half2 fadeAndFog : TEXCOORD4;
        };

        Varyings Transform(Attributes input)
        {
            UNITY_SETUP_INSTANCE_ID(input);
            Varyings output;
            float3 origin = TransformObjectToWorld(float3(0, 0, 0));
            float3 position = TransformObjectToWorld(input.positionOS.xyz);
            float distanceToCamera = distance(origin, _WorldSpaceCameraPos);

            float yaw = radians(_WindYaw);
            float2 direction = float2(sin(yaw), cos(yaw));
            float phase = dot(position.xz, direction) / _WindWavelength * TWO_PI - _Time.y * _WindSpeed;
            float sway = _WindIntensity * (position.y - origin.y) * step(distanceToCamera, _WindDistance);
            position.xz += direction * sin(phase) * sway;

            VertexNormalInputs normals = GetVertexNormalInputs(input.normalOS, input.tangentOS);
            output.positionWS = position;
            output.positionCS = TransformWorldToHClip(position);
            output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
            output.normalWS = normals.normalWS;
            output.tangentWS = half4(normals.tangentWS, input.tangentOS.w * GetOddNegativeScale());
            output.fadeAndFog = half2(1 - smoothstep(_FadeStart, _FadeEnd, distanceToCamera), ComputeFogFactor(output.positionCS.z));
            return output;
        }

        half4 ClippedBase(Varyings input)
        {
            half4 base = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
            clip(base.a - _Cutoff);
            clip(input.fadeAndFog.x - InterleavedGradientNoise(input.positionCS.xy, 0) - 0.001);
            return base;
        }

        half3 SurfaceNormal(Varyings input, bool isFront)
        {
            half3 normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv), _BumpScale);
            half3 normalWS = input.normalWS * (isFront ? 1 : -1);
            half3 bitangentWS = input.tangentWS.w * cross(normalWS, input.tangentWS.xyz);
            return NormalizeNormalPerPixel(TransformTangentToWorld(normalTS, half3x3(input.tangentWS.xyz, bitangentWS, normalWS)));
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Transform
            #pragma fragment Fragment
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _FORWARD_PLUS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #define _ENVIRONMENTREFLECTIONS_OFF

            half4 Fragment(Varyings input, bool isFront : SV_IsFrontFace) : SV_Target
            {
                half4 base = ClippedBase(input);
                half4 mask = SAMPLE_TEXTURE2D(_MaskMap, sampler_MaskMap, input.uv);

                InputData lighting = (InputData)0;
                lighting.positionWS = input.positionWS;
                lighting.positionCS = input.positionCS;
                lighting.normalWS = SurfaceNormal(input, isFront);
                lighting.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                lighting.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                lighting.bakedGI = SampleSH(lighting.normalWS);
                lighting.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                lighting.shadowMask = half4(1, 1, 1, 1);

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = base.rgb * _BaseColor.rgb;
                surface.alpha = 1;
                surface.normalTS = half3(0, 0, 1);
                surface.occlusion = lerp(1, mask.g, _OcclusionStrength);
                surface.smoothness = mask.a * _Smoothness;

                half4 color = UniversalFragmentPBR(lighting, surface);
                color.rgb = MixFog(color.rgb, input.fadeAndFog.y);
                return color;
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex ShadowVertex
            #pragma fragment Fragment
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            Varyings ShadowVertex(Attributes input)
            {
                Varyings output = Transform(input);
            #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 direction = normalize(_LightPosition - output.positionWS);
            #else
                float3 direction = _LightDirection;
            #endif
                output.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(output.positionWS, output.normalWS, direction)));
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                ClippedBase(input);
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Transform
            #pragma fragment Fragment
            #pragma multi_compile_instancing

            half Fragment(Varyings input) : SV_Target
            {
                ClippedBase(input);
                return input.positionCS.z;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma vertex Transform
            #pragma fragment Fragment
            #pragma multi_compile_instancing

            half4 Fragment(Varyings input, bool isFront : SV_IsFrontFace) : SV_Target
            {
                ClippedBase(input);
                return half4(SurfaceNormal(input, isFront), 0);
            }
            ENDHLSL
        }
    }
}
