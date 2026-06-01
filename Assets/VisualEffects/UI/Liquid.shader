Shader "UI/LiquidWave"
{
    Properties
    {
        _MainTex      ("Texture", 2D)      = "white" {}
        _Amplitude    ("Amplitude", Float) = 0.03
        _Frequency    ("Frequency", Float) = 4.0
        _Speed        ("Speed", Float)     = 1.5

        _StencilComp      ("Stencil Comparison", Float) = 8
        _Stencil          ("Stencil ID",         Float) = 0
        _StencilOp        ("Stencil Operation",  Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask  ("Stencil Read Mask",  Float) = 255
        _ColorMask        ("Color Mask",         Float) = 15
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent"
               "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }

        Stencil
        {
            Ref       [_Stencil]
            Comp      [_StencilComp]
            Pass      [_StencilOp]
            ReadMask  [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
                float4 color  : COLOR;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                float2 uv       : TEXCOORD0;
                float4 worldPos : TEXCOORD1;
                float4 color    : COLOR;
            };

            sampler2D _MainTex;
            float4    _MainTex_ST;
            float     _Amplitude;
            float     _Frequency;
            float     _Speed;
            float4    _ClipRect;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex   = UnityObjectToClipPos(v.vertex);
                o.uv       = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = v.vertex;
                o.color    = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float t   = _Time.y * _Speed;

                uv.x += sin(uv.y * _Frequency * 6.2832 + t)          * _Amplitude;
                uv.y += sin(uv.x * _Frequency * 6.2832 + t + 1.5708) * _Amplitude;

                fixed4 col = tex2D(_MainTex, uv) * i.color;
                col.a *= UnityGet2DClipping(i.worldPos.xy, _ClipRect);
                clip(col.a - 0.001);
                return col;
            }
            ENDCG
        }
    }
}
