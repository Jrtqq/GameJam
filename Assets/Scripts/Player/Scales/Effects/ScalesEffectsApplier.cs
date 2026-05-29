using UnityEngine;

namespace BlueBeard.Player.Scales.Effects
{
    public class ScalesEffectsApplier : MonoBehaviour
    {
        [SerializeField] private HorrorShaderVariablesDriver driver;
        [SerializeField] private ScaleController scaleController;
        [SerializeField] private AnimationCurve fearToIntensityCurve;

        [SerializeField] private float lerpSpeed = 5;

        private void Update()
        {
            driver.Intensity = Mathf.Lerp(
                driver.Intensity,
                fearToIntensityCurve.Evaluate(scaleController.Fear.Value),
                lerpSpeed * Time.deltaTime
                );
        }
    }
}