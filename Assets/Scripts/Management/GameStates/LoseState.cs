using BlueBeard.Congiguration;
using BlueBeard.Management;
using BlueBeard.Management.Contexts;
using BlueBeard.Management.GameStates;
using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlueBeard.Management.GameStates
{
    public class LoseState : IGameState
    {
        private GameStatesConfig config;

        private float t = 0;

        public LoseState(GameStatesConfig config)
        {
            this.config = config;
        }

        public void OnEnter()
        {
            //Vector3 currentCameraPos = PlayerContext.Instance.CameraTransform.position;
            //PlayerContext.Instance.CameraTransform.position = new(currentCameraPos.x, config.DeadHeadY, currentCameraPos.z);

            //PlayerContext.Instance.DisablePlayer();
        }

        public void OnExit()
        {

        }

        public void OnUpdate()
        {
            t += Time.deltaTime;

            if (t >= Time.deltaTime)
                SceneManager.LoadScene(2);
        }
    }
}