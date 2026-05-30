using BlueBeard.Congiguration;
using BlueBeard.DialogSystem;
using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public class ExplorationState : IGameState
    {
        private GameStatesConfig config;

        public ExplorationState(GameStatesConfig config)
        {
            this.config = config;
        }

        public void OnEnter()
        {
            ExploreTimer.Instance.ResetSelf(config.ExplorationTime);
            ExploreTimer.Instance.gameObject.SetActive(true);
            ExploreTimer.Instance.Reached += OnTimeOut;
        }

        public void OnExit()
        {
            ExploreTimer.Instance.Reached -= OnTimeOut;
        }

        public void OnUpdate()
        {

        }

        private void OnTimeOut()
        {
            ExploreTimer.Instance.gameObject.SetActive(false);
            GameFlowController.Instance.SwitchState<HidingState>();
        }
    }
}
