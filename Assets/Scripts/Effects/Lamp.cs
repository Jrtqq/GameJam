using System.Collections;
using UnityEngine;

public class Lamp : MonoBehaviour
{
    [SerializeField] private float maxIntensity = 2.5f;
    [SerializeField] private float minIntensity = 0.05f;
    [Range(0.5f, 30f)]
    [SerializeField] private float flickerRate = 8f;
    [Range(0f, 1f)]
    [SerializeField] private float flickerChaos = 0.7f;
    [Range(0f, 1f)]
    [SerializeField] private float blackoutChance = 0.15f;
    [Range(0f, 2f)]
    [SerializeField] private float maxBlackoutDuration = 0.4f;
    [Range(0f, 0.3f)]
    [SerializeField] private float restoreSmoothing = 0.08f;
    [SerializeField] private bool flickOnEnable = false;

    private new Light light;
    private float nextFlickerTime;
    private float _targetIntensity;
    private bool inBlackout;
    private float blackoutEndTime;
    private float noiseOffset;

    private Coroutine coroutine;

    private void Awake()
    {
        light = GetComponent<Light>();
        noiseOffset = Random.Range(0f, 100f);
        _targetIntensity = maxIntensity;
        light.intensity = maxIntensity;
    }

    private void OnEnable()
    {
        if (flickOnEnable)
            Activate(true);
    }

    private void OnDisable()
    {
        Deactivate();
    }

    public void Activate(bool flickering = false)
    {
        if (coroutine != null)
            StopCoroutine(coroutine);

        if (flickering)
            coroutine = StartCoroutine(Flick());

        light.intensity = maxIntensity;
        light.enabled = true;
    }

    public void Deactivate()
    {
        if (coroutine != null)
            StopCoroutine(coroutine);

        light.enabled = false;
    }

    private IEnumerator Flick()
    {
        while (true)
        {
            float now = Time.time;

            if (inBlackout)
            {
                light.intensity = 0f;

                if (now >= blackoutEndTime)
                {
                    inBlackout = false;
                    _targetIntensity = maxIntensity;
                    nextFlickerTime = now + CalcNextInterval();
                }

                yield return null;
                continue;
            }

            if (now >= nextFlickerTime)
            {
                if (Random.value < blackoutChance)
                {
                    inBlackout = true;
                    light.intensity = 0f;
                    blackoutEndTime = now + Random.Range(0.016f, maxBlackoutDuration);
                    yield return null;
                    continue;
                }

                _targetIntensity = Random.value < 0.4f
                    ? Random.Range(minIntensity, maxIntensity * 0.35f)
                    : Random.Range(maxIntensity * 0.75f, maxIntensity);

                nextFlickerTime = now + CalcNextInterval();
            }

            float noise = Mathf.PerlinNoise(noiseOffset + now * 4.5f, 0f);
            float desired = Mathf.Clamp(
                _targetIntensity + Mathf.Lerp(-0.12f, 0.12f, noise) * maxIntensity,
                0f, maxIntensity);

            light.intensity = restoreSmoothing > 0.001f
                ? Mathf.Lerp(light.intensity, desired, Time.deltaTime / restoreSmoothing)
                : desired;

            yield return null;
        }
    }

    private float CalcNextInterval()
    {
        float base_ = 1f / Mathf.Max(flickerRate, 0.01f);
        return Mathf.Max(Random.Range(base_ - base_ * flickerChaos, base_ + base_ * flickerChaos), 0.008f);
    }
}