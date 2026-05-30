using BlueBeard.Congiguration;
using BlueBeard.Management;
using BlueBeard.Management.Contexts;
using BlueBeard.Management.GameStates;
using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public class LoseState : IGameState
    {
        private GameStatesConfig config;

        public LoseState(GameStatesConfig config)
        {
            this.config = config;
        }

        public void OnEnter()
        {
            Vector3 currentCameraPos = PlayerContext.Instance.CameraTransform.position;
            PlayerContext.Instance.CameraTransform.position = new(currentCameraPos.x, config.DeadHeadY, currentCameraPos.z);

            PlayerContext.Instance.DisablePlayer();
        }

        public void OnExit()
        {

        }

        public void OnUpdate()
        {

        }
    }
}