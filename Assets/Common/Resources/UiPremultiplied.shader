Shader "Hidden/GameHub/UiPremultiplied"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UI_GAMMA_BLEND

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float4 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                half4 color : COLOR;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float4 _ClipRect;

            half Solve(half alpha, half color, half background)
            {
                half span = pow(color, 2.2) - pow(background, 2.2);
                if (abs(span) < 0.0001)
                    return alpha;

                return saturate((pow(alpha * color + (1.0 - alpha) * background, 2.2) - pow(background, 2.2)) / span);
            }

            half3 SrgbToLinear(half3 value)
            {
                half3 low = value / 12.92;
                half3 high = pow((value + 0.055) / 1.055, 2.4);
                return value <= 0.04045 ? low : high;
            }

            v2f vert(appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(v.vertex);
                half alpha = v.texcoord.x;
                bool additive = alpha <= 0.002;
                half3 shade = additive ? v.texcoord.yzw : saturate(v.texcoord.yzw);
                if (!IsGammaSpace())
                {
                    #ifdef UI_GAMMA_BLEND
                    if (!additive)
                    {
                        half luminance = dot(shade, half3(0.2126, 0.7152, 0.0722));
                        half coverage = alpha * v.color.a;
                        coverage = lerp(Solve(coverage, luminance, 0.35), Solve(coverage, luminance, 0.04), smoothstep(0.05, 0.25, luminance));
                        o.color = half4(SrgbToLinear(shade) * coverage, coverage);
                        return o;
                    }
                    #endif

                    shade = SrgbToLinear(shade);
                }

                if (!additive)
                    shade *= alpha;

                half fade = v.color.a;
                o.color = half4(shade * fade, alpha * fade);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                half4 color = i.color;
                #ifdef UNITY_UI_CLIP_RECT
                color *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif
                return color;
            }
            ENDCG
        }
    }
}
