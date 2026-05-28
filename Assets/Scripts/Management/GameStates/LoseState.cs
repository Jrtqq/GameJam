using BlueBeard.Congiguration;
using BlueBeard.Management;
using BlueBeard.Management.Contexts;
using BlueBeard.Management.GameStates;
using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public class LoseState : IGameState
    {
        private GameFlowController controller;
        private GameStatesConfig config;
        private PlayerContext playerContext;

        public LoseState(GameFlowController controller, GameStatesConfig config, PlayerContext playerContext)
        {
            this.controller = controller;
            this.config = config;
            this.playerContext = playerContext;
        }

        public void OnEnter()
        {
            Vector3 currentCameraPos = playerContext.CameraTransform.position;
            playerContext.CameraTransform.position = new(currentCameraPos.x, config.DeadHeadY, currentCameraPos.z);

            playerContext.DisablePlayer();
        }

        public void OnExit()
        {

        }

        public void OnUpdate()
        {

        }
    }
}