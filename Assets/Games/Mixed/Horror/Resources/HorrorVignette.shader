Shader "Hidden/GameHub/HorrorVignette"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Strength ("Strength", Float) = 0.3
        _Pulse ("Pulse", Float) = 0
        _Tint ("Tint", Color) = (0.55, 0, 0, 1)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            float _Strength;
            float _Pulse;
            fixed4 _Tint;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv - 0.5;
                uv.x *= _ScreenParams.x / _ScreenParams.y;
                float inner = lerp(0.75, 0.3, _Strength) - (_Pulse * 0.08 * _Strength);
                float shade = smoothstep(inner, inner + 0.5, length(uv));
                float3 color = _Tint.rgb * _Pulse * _Strength * 0.45;
                return fixed4(color, shade * saturate(_Strength + 0.25));
            }
            ENDCG
        }
    }
}
