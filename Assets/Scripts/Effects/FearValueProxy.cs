using BlueBeard.Management;
using BlueBeard.Management.Contexts;
using BlueBeard.Management.GameStates;
using BlueBeard.Rooms;
using UnityEngine;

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
                if (PlayerContext.Instance.CurrentRoom == RoomType.Safe && DoorsContext.Instance.SafeDoor.Opened == false)
                {
                    IntensityValue = Mathf.Lerp(
                        IntensityValue,
                        0.5f,
                        lerpSpeed * Time.deltaTime
                        );
                }
                else
                {
                    IntensityValue = Mathf.Lerp(
                        IntensityValue,
                        1,
                        lerpSpeed * Time.deltaTime
                        );
                }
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