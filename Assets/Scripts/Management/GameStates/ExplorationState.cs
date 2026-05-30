using BlueBeard.Congiguration;
using BlueBeard.DialogSystem;
using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public class ExplorationState : IGameState
    {
        private GameFlowController controller;
        private GameStatesConfig config;
        private CrowdVoice crowdController;
        private ExploreTimer timer;

        public ExplorationState(GameFlowController controller, CrowdVoice crowdController, ExploreTimer timer, GameStatesConfig config)
        {
            this.controller = controller;
            this.crowdController = crowdController;
            this.config = config;
            this.timer = timer;
        }

        public void OnEnter()
        {
            timer.ResetSelf(config.ExplorationTime);
            timer.gameObject.SetActive(true);
            timer.Reached += OnTimeOut;
        }

        public void OnExit()
        {
            timer.Reached -= OnTimeOut;
        }

        public void OnUpdate()
        {

        }

        private void OnTimeOut()
        {
            timer.gameObject.SetActive(false);
            controller.SwitchState<HidingState>();
        }
    }
}
