using BlueBeard.Congiguration;
using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public class ExplorationState : IGameState
    {
        private GameFlowController controller;
        private GameStatesConfig config;

        private float timeEvaluated;

        public ExplorationState(GameFlowController controller, GameStatesConfig config)
        {
            this.controller = controller;
            this.config = config;
        }

        public void OnEnter()
        {
            timeEvaluated = 0;
        }

        public void OnExit()
        {
        }

        public void OnUpdate()
        {
            timeEvaluated += Time.deltaTime;

            if (timeEvaluated >= config.ExplorationTime)
            {
                controller.SwitchState<HidingState>();
            }
        }
    }
}
