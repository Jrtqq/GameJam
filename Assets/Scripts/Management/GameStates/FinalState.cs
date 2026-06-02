using BlueBeard.Congiguration;
using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public class FinalState : IGameState
    {
        private GameStatesConfig config;

        public FinalState(GameStatesConfig config)
        {
            this.config = config;
        }

        public void OnEnter()
        {
            GameFlowController.Instance.StartNewLoop();
            FinalContext.Instance.SetupFinal();
        }

        public void OnExit()
        {
        }

        public void OnUpdate()
        {
            
        }
    }
}