using BlueBeard.Management.Contexts;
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
        }

        private void OnDisable()
        {
            InputController.Instance.Input.Player.Pause.performed -= OnPauseButton;
        }

        private void OnPauseButton(InputAction.CallbackContext context)
        {
            if (Time.timeScale <= 0)
                Time.timeScale = 1;
            else
                Time.timeScale = 0;

            bool unpaused = Time.timeScale > 0;

            playerContex.Mover.enabled = unpaused;
            playerContex.InteractionSystem.enabled = unpaused;
            playerContex.ScaleController.enabled = unpaused;

            Paused?.Invoke(unpaused == false);
        }
    }
}
