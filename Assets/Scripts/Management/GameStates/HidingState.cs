using BlueBeard.Congiguration;
using BlueBeard.Management.Contexts;
using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public class HidingState : IGameState
    {
        private GameStatesConfig config;

        private Vector3 dedPosition; //ded is a jokey name for the main antagonist
        private float timeEvaluated;

        public HidingState(GameStatesConfig config)
        {
            this.config = config;
        }

        public void OnEnter()
        {
            Ded.Instance.Transform.position = config.DedStartingPosition;
            Ded.Instance.gameObject.SetActive(true);
            dedPosition = config.DedStartingPosition;
            timeEvaluated = 0;
        }

        public void OnExit()
        {
            Ded.Instance.Transform.gameObject.SetActive(false);
        }

        public void OnUpdate()
        {
            timeEvaluated += Time.deltaTime;

            if (timeEvaluated >= config.HideDuration)
            {
                GameFlowController.Instance.SwitchState<IdleState>();
            }
            else
            {
                ProcessDed();
            }
        }

        private void ProcessDed()
        {
            Vector3 delta = config.DedTargetPosition - dedPosition;
            dedPosition += config.DedSpeed * Time.deltaTime * delta.normalized;
            Ded.Instance.Transform.position = dedPosition;

            if (PlayerContext.Instance.CurrentRoom == Rooms.RoomType.Safe && DoorsContext.Instance.SafeDoor.Opened == false)
                return;
            else if ((PlayerContext.Instance.Position - dedPosition).sqrMagnitude <= config.DedDeathDistance * config.DedDeathDistance)
                GameFlowController.Instance.SwitchState<LoseState>();
        }
    }
}
