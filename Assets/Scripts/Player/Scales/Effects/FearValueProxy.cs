using BlueBeard.Management;
using BlueBeard.Management.GameStates;
using UnityEngine;

namespace BlueBeard.Player.Scales.Effects
{
    public class FearValueProxy : MonoBehaviour
    {
        [SerializeField] private ScaleController scaleController;
        [SerializeField] private AnimationCurve fearToIntensityCurve;

        [SerializeField] private float lerpSpeed = 5;

        private bool isHiding = false;

        [field:SerializeField] public static float IntensityValue { get; private set; }
        [field: SerializeField] public static float HidingMultiplier { get; private set; }

        private void OnEnable()
        {
            GameFlowController.Instance.StateChanged += OnGameStateChanged;
        }

        private void OnDisable()
        {
            GameFlowController.Instance.StateChanged -= OnGameStateChanged;
        }

        private void Update()
        {
            if (isHiding)
            {
                IntensityValue = Mathf.Lerp(
                    IntensityValue,
                    1 - scaleController.Determination.Value * 0.5f,
                    lerpSpeed * Time.deltaTime
                    );
            }
            else
            {
                IntensityValue = Mathf.Lerp(
                    IntensityValue,
                    fearToIntensityCurve.Evaluate(scaleController.Fear.Value),
                    lerpSpeed * Time.deltaTime
                    );
            }

            HidingMultiplier = Mathf.Lerp(HidingMultiplier, isHiding ? 1 : 0, lerpSpeed * Time.deltaTime);
        }

        private void OnGameStateChanged(IGameState state)
        {
            isHiding = state is HidingState;
        }
    }
}