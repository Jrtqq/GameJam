using BlueBeard.Items.System;
using BlueBeard.Management.Contexts;
using BlueBeard.Player.Input;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class FinalDiary : MonoBehaviour, IActivatable
{
    [SerializeField] private GameObject diaryMenu;

    public event Action<object> Triggered;

    //private bool opened = false;

    private void OnEnable()
    {
        InputController.Instance.Input.Player.Pause.performed += CloseSelf;
    }

    private void OnDisable()
    {
        InputController.Instance.Input.Player.Pause.performed -= CloseSelf;
    }

    public void Interact()
    {
        //opened = true;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        diaryMenu.SetActive(true);

        InputController.Instance.Input.Player.Move.Disable();
        InputController.Instance.Input.Player.Look.Disable();
        InputController.Instance.Input.Player.Jump.Disable();
        InputController.Instance.Input.Player.Interact.Disable();

        //PlayerContext.Instance.Mover.enabled = false;
        //PlayerContext.Instance.InteractionSystem.enabled = false;

        Triggered?.Invoke(this);
    }

    private void CloseSelf(InputAction.CallbackContext context)
    {
        //opened = false;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        diaryMenu.SetActive(false);

        InputController.Instance.Input.Player.Move.Enable();
        InputController.Instance.Input.Player.Look.Enable();
        InputController.Instance.Input.Player.Jump.Enable();
        InputController.Instance.Input.Player.Interact.Enable();

        //PlayerContext.Instance.Mover.enabled = true;
        //PlayerContext.Instance.InteractionSystem.enabled = true;
    }
}