using BlueBeard.Management;
using BlueBeard.Management.Contexts;
using BlueBeard.Management.GameStates;
using UnityEngine;

namespace BlueBeard.Player.Scales
{
    public class ScaleController : MonoBehaviour
    {
        public Fear Fear { get; private set; }
        public Compassion Compassion { get; private set; }
        public Determination Determination { get; private set; }

        private void Awake()
        {
            Fear = new Fear(this);
            Compassion = new Compassion();
            Determination = new Determination();
        }

        private void OnEnable()
        {
            GameFlowController.Instance.StateChanged += OnGameStateChanged;
        }

        private void OnDisable()
        {
            GameFlowController.Instance.StateChanged -= OnGameStateChanged;
        }

        public void Add(Scales type, float value)
        {
            switch (type)
            {
                case Scales.Fear:
                    Fear.Value = Fear._value + value;
                    break;
                case Scales.Compassion:
                    Compassion.Value += value;
                    break;
                case Scales.Determination:
                    Determination.Value += value;
                    break;
            }
        }

        private void OnGameStateChanged(IGameState state)
        {
            if (state is IdleState)
            {
                Fear.Value = 0.1f;
            }
            else if (state is ExplorationState)
            {
                Fear.Value = 0.3f;
            }
            else if (state is FinalRoomState)
            {
                Fear.Value = 0.5f;
            }
        }
    }
}