using BlueBeard.Management.Contexts;
using BlueBeard.Player.Scales.Effects;
using UnityEngine;
using UnityEngine.UI;

namespace BlueBeard.Effects
{
    [DefaultExecutionOrder(-1000)]
    public sealed class ShadersVariablesDriver : MonoBehaviour
    {
        [SerializeField] private FearValueProxy proxy;
        [SerializeField] private Material distortion;
        [SerializeField] private Material grainVignette;
        [SerializeField] private Material liquidCompassion;
        [SerializeField] private Material liquidDetermination;
        [SerializeField] private Image compassion;
        [SerializeField] private Image determination;

        [SerializeField] private float amplitude = -0.24f;
        [SerializeField] private float smoothTime = 0.12f;

        private float _xValue;
        private float _yValue;
        private float _xVelocity;
        private float _yVelocity;

        private static readonly int StretchXID = Shader.PropertyToID("_StretchX");
        private static readonly int StretchYID = Shader.PropertyToID("_StretchY");
        private static readonly int IntensityID = Shader.PropertyToID("_Intensity");
        private static readonly int GrainIntensityID = Shader.PropertyToID("_GrainIntensity");
        private static readonly int FillID = Shader.PropertyToID("_FillAmount");
        private static readonly int TimeID = Shader.PropertyToID("_UnscaledTime");

        private float grain;

        private float defaultFov;

        private void Awake()
        {
            defaultFov = Camera.main.fieldOfView;

            Shader.SetGlobalFloat(StretchXID, 0f);
            Shader.SetGlobalFloat(StretchYID, 0f);

            liquidCompassion = compassion.material;
            liquidDetermination = determination.material;
        }

        private void LateUpdate()
        {
            Camera.main.fieldOfView = defaultFov - 10 * FearValueProxy.IntensityValue;


            float t = Mathf.Repeat(Time.time, 200f);

            float intensityGate = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.7f, 1f, FearValueProxy.IntensityValue));

            float xTimeGate = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 100f, t));
            float yTimeGate = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(100f, 200f, t));

            float xTarget = amplitude * intensityGate * xTimeGate;
            float yTarget = amplitude * intensityGate * yTimeGate;

            _xValue = Mathf.SmoothDamp(_xValue, xTarget, ref _xVelocity, smoothTime);
            _yValue = Mathf.SmoothDamp(_yValue, yTarget, ref _yVelocity, smoothTime);

            distortion.SetFloat(StretchXID, _xValue);
            distortion.SetFloat(StretchYID, _yValue);


            if (FearValueProxy.Hiding == false)
                grain = Mathf.Lerp(0, 0.05f, FearValueProxy.IntensityValue);
            else
                grain = Mathf.Lerp(grain, FearValueProxy.IntensityValue, smoothTime);

            grainVignette.SetFloat(GrainIntensityID, grain);


            distortion.SetFloat(IntensityID, FearValueProxy.IntensityValue);
            grainVignette.SetFloat(IntensityID, FearValueProxy.IntensityValue);

            liquidCompassion.SetFloat(FillID, PlayerContext.Instance.ScaleController.Compassion.Value);
            liquidDetermination.SetFloat(FillID, PlayerContext.Instance.ScaleController.Determination.Value);
            liquidCompassion.SetFloat(TimeID, Time.unscaledTime);
            liquidDetermination.SetFloat(TimeID, Time.unscaledTime);
        }
    }
}