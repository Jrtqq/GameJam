Shader "Horror/FullscreenDistortion"
{
    Properties
    {
        _Intensity ("Intensity", Range(0, 1)) = 1
        _Perspective ("_Perspective", Float) = 1
        
        _RotX ("_RotX", Range(0, 1)) = 1
        _BaseX ("_BaseX", Float) = 0
        _SpeedX ("_SpeedX", Float) = 1
        _PhaseX ("_PhaseX", Float) = 0
        _AmpX ("_AmpX", Float) = 1
        
        _RotY ("_RotY", Range(0, 1)) = 1
        _BaseY ("_BaseY", Float) = 0
        _SpeedY ("_SpeedY", Float) = 1
        _PhaseY ("_PhaseY", Float) = 0
        _AmpY ("_AmpY", Float) = 1
        
        _RotZ ("_RotZ", Range(0, 1)) = 1
        _BaseZ ("_BaseZ", Float) = 0
        _SpeedZ ("_SpeedZ", Float) = 1
        _PhaseZ ("_PhaseZ", Float) = 0
        _AmpZ ("_AmpZ", Float) = 1

        _StretchX ("_StretchX", Float) = 1
        _StretchY ("_StretchY", Float) = 1

        _Distortion ("_Distortion", Range(0, 1)) = 1
        _SinLength ("_SinLength", Float) = 0.03
        _RecurDistance ("_RecurDistance", Float) = 7
        _SinSpeedX ("_SinSpeedX", Float) = 1.3
        _SinSpeedY ("_SinSpeedY", Float) = 1.1
        _WaveStrength ("_WaveStrength", Float) = 0.02
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "FullscreenPass"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            SAMPLER(sampler_BlitTexture);

            float _Intensity;
            float _Perspective;

            float _RotX;
            float _BaseX;
            float _SpeedX;
            float _PhaseX;
            float _AmpX;
            
            float _RotY;
            float _BaseY;
            float _SpeedY;
            float _PhaseY;
            float _AmpY;
            
            float _RotZ;
            float _BaseZ;
            float _SpeedZ;
            float _PhaseZ;
            float _AmpZ;

            float _StretchX;
            float _StretchY;

            float _Distortion;
            float _SinLength;
            float _RecurDistance;
            float _SinSpeedX;
            float _SinSpeedY;
            float _WaveStrength;

            float2 TiltUV(float2 uv, float rotX, float rotY, float rotZ, float perspective)
            {
                float2 p = uv - 0.5;
                float3 v = float3(p, 0.0);

                float sx = sin(rotX);
                float cx = cos(rotX);

                float sy = sin(rotY);
                float cy = cos(rotY);

                float sz = sin(rotZ);
                float cz = cos(rotZ);

                v.yz = float2(
                    v.y * cx - v.z * sx,
                    v.y * sx + v.z * cx
                );

                v.xz = float2(
                    v.x * cy + v.z * sy,
                   -v.x * sy + v.z * cy
                );

                v.xy = float2(
                    v.x * cz - v.y * sz,
                    v.x * sz + v.y * cz
                );

                float d = max(perspective + v.z, 0.0001);
                return (v.xy / d) + 0.5;
            }

            float2 StretchUV(float2 uv)
            {
                float2 p = uv - 0.5;

                p.x *= 1.0 + _StretchX;
                p.y *= 1.0 + _StretchY;

                return p + 0.5;
            }

            float2 DistortUV(float2 uv)
            {


                float t = _Time.y;

                float2 p = uv - 0.5;

                float waveX = sin((p.y * _RecurDistance + t * _SinSpeedX)) * _SinLength;
                float waveY = cos((p.x * _RecurDistance - 1 - t * _SinSpeedY)) * _SinLength;
            
                float r = dot(p, p);
                float2 bend = p * r * 0.08;

                float2 warp;
                warp.x = sin((p.y * (_RecurDistance + 2.0) + t * (_SpeedX * 1.4)) + waveY * 8.0) * _WaveStrength;
                warp.y = cos((p.x * (_RecurDistance + 1.0) - t * (_SpeedY * 1.2)) + waveX * 8.0) * _WaveStrength;

                float intensityMask = saturate((_Intensity - 0.7) / 0.3);

                float2 offset = (float2(waveX, waveY) + warp - bend) * intensityMask * _Distortion;

                return uv + offset;
            }


            half4 Frag(Varyings input) : SV_Target
            {
                float t = _Time.y;
            
                float rotationX = _BaseX + sin(t * _SpeedX + _PhaseX) * _AmpX * _Intensity * _RotX;
                float rotationY = _BaseY + sin(t * _SpeedY + _PhaseY) * _AmpY * _Intensity * _RotY;
                float rotationZ = _BaseZ + sin(t * _SpeedZ + _PhaseZ) * _AmpZ * _Intensity * _RotZ;
            
                float2 uv = input.texcoord;
                float2 warpedUV = TiltUV(uv, rotationX, rotationY, rotationZ, _Perspective);
                float2 stretchedUV = StretchUV(warpedUV);
                float2 distortedUV = DistortUV(stretchedUV);

                return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_BlitTexture, distortedUV);
            }
            ENDHLSL
        }
    }
}