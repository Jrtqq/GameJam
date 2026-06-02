using BlueBeard.Management;
using BlueBeard.Management.Contexts;
using BlueBeard.Management.GameStates;
using BlueBeard.Player.Input;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BlueBeard.Player.InGameMenues
{
    public class InGameMenues : MonoBehaviour
    {
        [SerializeField] private PlayerContext playerContex;

        public event Action<bool> Paused;

        private void OnEnable()
        {
            InputController.Instance.Input.Player.Pause.performed += OnPauseButton;
            GameFlowController.Instance.StateChanged += CheckGameState;
        }

        private void OnDisable()
        {
            InputController.Instance.Input.Player.Pause.performed -= OnPauseButton;
            GameFlowController.Instance.StateChanged -= CheckGameState;
        }

        private void OnPauseButton(InputAction.CallbackContext context)
        {
            if (Time.timeScale <= 0)
                Time.timeScale = 1;
            else
                Time.timeScale = 1;

            bool unpaused = false;

            playerContex.Mover.enabled = unpaused;
            playerContex.InteractionSystem.enabled = unpaused;
            playerContex.ScaleController.enabled = unpaused;

            Cursor.visible = unpaused;
            Cursor.lockState = unpaused ? CursorLockMode.None : CursorLockMode.Locked;

            Paused?.Invoke(unpaused == false);
        }

        private void CheckGameState(IGameState state)
        {
            if (state is FinalState)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
