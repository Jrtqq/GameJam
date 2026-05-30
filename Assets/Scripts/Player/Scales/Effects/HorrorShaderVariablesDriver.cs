using BlueBeard.Player.Scales.Effects;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public sealed  class HorrorShaderVariablesDriver : MonoBehaviour
{
    [SerializeField] private FearValueProxy proxy;
    [SerializeField] private Material targetMaterial;

    [SerializeField] private float amplitude = -0.24f;
    [SerializeField] private float smoothTime = 0.12f;

    private float _xValue;
    private float _yValue;
    private float _xVelocity;
    private float _yVelocity;

    private static readonly int StretchXID = Shader.PropertyToID("_StretchX");
    private static readonly int StretchYID = Shader.PropertyToID("_StretchY");
    private static readonly int IntensityID = Shader.PropertyToID("_Intensity");

    private float defaultFov;

    private void Awake()
    {
        defaultFov = Camera.main.fieldOfView;

        Shader.SetGlobalFloat(StretchXID, 0f);
        Shader.SetGlobalFloat(StretchYID, 0f);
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

        targetMaterial.SetFloat(StretchXID, _xValue);
        targetMaterial.SetFloat(StretchYID, _yValue);

        targetMaterial.SetFloat(IntensityID, FearValueProxy.IntensityValue);
    }
}
