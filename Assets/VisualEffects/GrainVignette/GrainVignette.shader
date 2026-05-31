Shader "Horror/VignetteGrain"
{
    Properties
    {
        _Intensity              ("_Intensity",              Range(0,1)) = 1.0

        _Center                 ("_Center",                 Vector)     = (0.5,0.5,0,0)
        _Radius                 ("_Radius",                 Float)      = 0.5
        _Softness               ("_Softness",               Float)      = 0.3
        _Roundness              ("_Roundness",              Float)      = 0.0

        _CenterAmplitude        ("_CenterAmplitude",       Float)      = 0.03
        _CenterSpeed            ("_CenterSpeed",           Float)      = 0.5
        _SoftnessAmplitude      ("_SoftnessAmplitude",     Float)      = 0.05
        _SoftnessSpeed          ("_SoftnessSpeed",         Float)      = 0.3
        _RoundnessAmplitude     ("_RoundnessAmplitude",    Float)      = 0.2
        _RoundnessSpeed         ("_RoundnessSpeed",        Float)      = 0.4

        _GrainIntensity         ("_GrainIntensity",        Range(0,1)) = 0.3
        _GrainSize              ("_GrainSize",             Float)      = 1.0
        _GrainFPS               ("_GrainFPS",              Float)      = 24.0
        _GrainVignetteBoost     ("_GrainVignetteBoost",   Range(0,2)) = 1.0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        ZTest Always ZWrite Off Cull Off

        Pass
        {
            Name "VignetteGrainPass"

            HLSLPROGRAM
            #pragma vertex   Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float2 _Center;
            float  _Radius, _Softness, _Roundness, _Intensity;
            float  _CenterAmplitude,    _CenterSpeed;
            float  _SoftnessAmplitude,  _SoftnessSpeed;
            float  _RoundnessAmplitude, _RoundnessSpeed;
            float  _GrainIntensity, _GrainSize, _GrainFPS, _GrainVignetteBoost;

            #define PHI 1.6180339887
            #define SQ2 1.4142135624
            #define SQ3 1.7320508076
            #define SQ5 2.2360679775

            float Hash13(float3 p)
            {
                p  = frac(p * float3(0.1031, 0.1030, 0.0973));
                p += dot(p, p.yxz + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv    = input.texcoord;
                half4  color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                float  t     = _Time.y;

                float2 center = _Center + _CenterAmplitude * float2(
                    sin(_CenterSpeed * t * PHI + SQ2),
                    sin(_CenterSpeed * t * SQ3 + SQ5)
                );

                float softness  = max(0.001, _Softness  + _SoftnessAmplitude  * sin(_SoftnessSpeed  * t * SQ2 + PHI));
                float roundness = max(0.0,   _Roundness + _RoundnessAmplitude * sin(_RoundnessSpeed * t * SQ5 + SQ3));

                float  aspect   = _ScreenParams.x * rcp(_ScreenParams.y);
                float2 d        = (uv - center) * float2(aspect, 1.0 + roundness);
                float  dist     = length(d);
                float  vignette = smoothstep(_Radius, _Radius + softness, dist) * _Intensity;

                float  frameIdx   = floor(t * _GrainFPS);
                float2 grainUV    = floor(uv * _ScreenParams.xy * rcp(_GrainSize));

                float  r          = Hash13(float3(grainUV, frameIdx));

                float  grainOn    = step(r, _GrainIntensity);
                float  grainNoise = frac(r * 127.1) * 2.0 - 1.0;
                float  grainAlpha = saturate(vignette * _GrainVignetteBoost);

                color.rgb = saturate(
                    color.rgb * (1.0 - vignette)
                    + grainOn * grainNoise * grainAlpha 
                );
                return color;
            }
            ENDHLSL
        }
    }
}