using UnityEngine;

[DefaultExecutionOrder(-1000)]
public sealed  class HorrorShaderVariablesDriver : MonoBehaviour
{
    [SerializeField] private Material targetMaterial;

    [Range(0f, 1f)]
    [SerializeField] private float intensity = 0f;

    [SerializeField] private float amplitude = 0.08f;
    [SerializeField] private float smoothTime = 0.12f;

    private float _xValue;
    private float _yValue;
    private float _xVelocity;
    private float _yVelocity;

    private static readonly int XStretchID = Shader.PropertyToID("_StretchX");
    private static readonly int YStretchID = Shader.PropertyToID("_StretchY");

    private void OnEnable()
    {
        Shader.SetGlobalFloat(XStretchID, 0f);
        Shader.SetGlobalFloat(YStretchID, 0f);
    }

    private void LateUpdate()
    {
        float t = Mathf.Repeat(Time.time, 200f);

        float intensityGate = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.7f, 1f, intensity));

        float xTimeGate = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 100f, t));
        float yTimeGate = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(100f, 200f, t));

        float xTarget = amplitude * intensityGate * xTimeGate;
        float yTarget = amplitude * intensityGate * yTimeGate;

        _xValue = Mathf.SmoothDamp(_xValue, xTarget, ref _xVelocity, smoothTime);
        _yValue = Mathf.SmoothDamp(_yValue, yTarget, ref _yVelocity, smoothTime);

        targetMaterial.SetFloat(XStretchID, _xValue);
        targetMaterial.SetFloat(YStretchID, _yValue);
    }
}
