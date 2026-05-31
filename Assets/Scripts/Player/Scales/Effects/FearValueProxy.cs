using BlueBeard.Management;
using BlueBeard.Management.GameStates;
using UnityEngine;
using UnityEngine.UIElements;

namespace BlueBeard.Player.Scales.Effects
{
    public class FearValueProxy : MonoBehaviour
    {
        [SerializeField] private ScaleController scaleController;
        [SerializeField] private AnimationCurve fearToIntensityCurve;

        [SerializeField] private float lerpSpeed = 5;

        [field:SerializeField] public static float IntensityValue { get; private set; }
        [field: SerializeField] public static bool Hiding { get; private set; }

        private void OnEnable()
        {
            IntensityValue = 0;
            Hiding = false;

            GameFlowController.Instance.StateChanged += OnGameStateChanged;
        }

        private void OnDisable()
        {
            GameFlowController.Instance.StateChanged -= OnGameStateChanged;
        }

        private void Update()
        {
            if (Hiding)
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
        }

        private void OnGameStateChanged(IGameState state)
        {
            Hiding = state is HidingState;
        }
    }
}