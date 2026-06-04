using BlueBeard.Management;
using BlueBeard.Management.Contexts;
using BlueBeard.Management.GameStates;
using BlueBeard.Player.Input;
using BlueBeard.Rooms;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BlueBeard.Player.InGameMenues
{
    public class InGameMenues : MonoBehaviour
    {
        [SerializeField] private PlayerContext playerContex;
        //[SerializeField] private GameObject inventoryUI;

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
                Time.timeScale = 0;

            bool unpaused = Time.timeScale > 0;

            playerContex.Mover.enabled = unpaused;
            playerContex.InteractionSystem.enabled = unpaused;
            playerContex.ScaleController.enabled = unpaused;
            //inventoryUI.SetActive(unpaused);

            if (StorageRooms.Instance.Current != null)
            {
                if (unpaused)
                    StorageRooms.Instance.Current.Music.Play();
                else
                    StorageRooms.Instance.Current.Music.Pause();
            }

            Cursor.visible = unpaused == false;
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
