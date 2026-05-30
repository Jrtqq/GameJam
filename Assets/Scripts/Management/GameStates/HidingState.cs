using BlueBeard.Congiguration;
using BlueBeard.Management.Contexts;
using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public class HidingState : IGameState
    {
        private GameFlowController controller;
        private GameStatesConfig config;
        private PlayerContext playerContext;
        private DoorsContext doorsContext;

        private Vector3 dedPosition; //ded is a jokey name for the main antagonist
        private float timeEvaluated;

        public HidingState(GameFlowController controller, GameStatesConfig config, PlayerContext playerContext, DoorsContext doorsContext)
        {
            this.controller = controller;
            this.config = config;
            this.playerContext = playerContext;
            this.doorsContext = doorsContext;
        }

        public void OnEnter()
        {
            dedPosition = config.DedStartingPosition;
            timeEvaluated = 0;
        }

        public void OnExit()
        {
        }

        public void OnUpdate()
        {
            timeEvaluated += Time.deltaTime;

            if (timeEvaluated >= config.HideDuration)
            {
                controller.SwitchState<IdleState>();
            }
            else
            {
                ProcessDed();
            }
        }

        private void ProcessDed()
        {
            Vector3 delta = playerContext.Position - dedPosition;
            dedPosition += config.DedSpeed * Time.deltaTime * delta.normalized;

            if (playerContext.CurrentRoom == Rooms.RoomType.Safe && doorsContext.SafeDoor.Opened == false)
                return;
            else if (delta.sqrMagnitude <= config.DedDeathDistance * config.DedDeathDistance)
                controller.SwitchState<LoseState>();
        }
    }
}
