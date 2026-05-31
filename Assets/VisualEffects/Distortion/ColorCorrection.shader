Shader "Horror/ColorCorrection"
{
    Properties
    {
        _HueMin ("_HueMin", Float) = 180
        _HueMax ("_HueMax", Float) = 260
        _MinSaturation ("_MinSaturation", Float) = 0.15
        _MinValue ("_MinValue", Float) = 0.1
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "FullscreenPass"

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            SAMPLER(sampler_BlitTexture);

            float _HueMin;        // Нижняя граница оттенка (default: 180)
            float _HueMax;        // Верхняя граница оттенка (default: 260)
            float _MinSaturation; // Минимальная насыщённость (default: 0.15)
            float _MinValue;      // Минимальная яркость (default: 0.1)

            float3 RGBtoHSV(float3 c)
            {
                float maxC = max(c.r, max(c.g, c.b));
                float minC = min(c.r, min(c.g, c.b));
                float delta = maxC - minC;

                float h = 0;
                if (delta > 0.0001)
                {
                    if (maxC == c.r)
                        h = 60.0 * fmod((c.g - c.b) / delta, 6.0);
                    else if (maxC == c.g)
                        h = 60.0 * ((c.b - c.r) / delta + 2.0);
                    else
                        h = 60.0 * ((c.r - c.g) / delta + 4.0);
                }

                if (h < 0) h += 360.0;

                float s = (maxC > 0.0001) ? delta / maxC : 0.0;
                float v = maxC;

                return float3(h, s, v);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 col = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, input.texcoord);

                float3 hsv = RGBtoHSV(col.rgb);
                float hue = hsv.x;
                float sat = hsv.y;
                float val = hsv.z;

                float _HueSoftness   = 8.0;
                float _SatSoftness   = 1; 

                float inHueLow  = smoothstep(_HueMin - _HueSoftness, _HueMin + _HueSoftness, hue);
                float inHueHigh = smoothstep(_HueMax + _HueSoftness, _HueMax - _HueSoftness, hue);
                float inHueRange = inHueLow * inHueHigh;

                float hasSaturation = smoothstep(_MinSaturation - _SatSoftness, _MinSaturation + _SatSoftness, sat);
                float hasBrightness = smoothstep(_MinValue - 0.05, _MinValue + 0.05, val);

                float isBlue = inHueRange * hasSaturation * hasBrightness;

                float gray = dot(col.rgb, float3(0.2126, 0.7152, 0.0722));
                col.rgb = lerp(float3(gray, gray, gray), col.rgb, isBlue);

                return col;
            }
            ENDHLSL
        }
    }
}
