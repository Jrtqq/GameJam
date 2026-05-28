using BlueBeard.Items.System;
using BlueBeard.Management.Contexts;
using BlueBeard.Player.Input;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BlueBeard.Player.ItemInteraction
{
    [Serializable]
    public class Inventory
    {
        [SerializeField] InputController inputController;

        private InteractionSystem interactionSystem;

        private IStorable[] items;
        private int fullness;

        public int Selected { get; private set; } = -1;
        public IStorable[] Items => items;
        public int Length => items.Length;

        public void Init(InteractionSystem system)
        {
            interactionSystem = system;

            items = new IStorable[5];
        }

        public void OnEnable()
        {
            inputController.TryInit();

            inputController.Input.Player.Interact.performed += OnInteractButton;
            inputController.Input.Player.Scroll.performed += OnScroll;
            inputController.Input.Player.Use.performed += UseItem;
            inputController.Input.Player.Throw.performed += ThrowItem;
        }

        public void OnDisable()
        {
            inputController.Input.Player.Interact.performed -= OnInteractButton;
            inputController.Input.Player.Scroll.performed -= OnScroll;
            inputController.Input.Player.Use.performed -= UseItem;
            inputController.Input.Player.Throw.performed -= ThrowItem;
        }

        private void UseItem(InputAction.CallbackContext context)
        {
            if (Selected >= 0 && Selected < items.Length && items[Selected] != null)
            {
                items[Selected].Use(GetNeededContext());
            }
        }

        private void ThrowItem(InputAction.CallbackContext context)
        {
            if (Selected >= 0 && Selected < items.Length && items[Selected] != null)
            {
                items[Selected].Throw(GetNeededContext());
                items[Selected] = null;

                fullness--;
            }

        }

        private void OnInteractButton(InputAction.CallbackContext context)
        {
            if (interactionSystem.Pointed != null 
                && interactionSystem.Pointed is IStorable
                && fullness < items.Length)
            {
                IStorable item = interactionSystem.Pointed as IStorable;
                items[Array.IndexOf(items, null)] = item.Take(default);

                fullness++;
            }
        }

        private void OnScroll(InputAction.CallbackContext context)
        {
            if (inputController.Input.Player.Click.IsPressed() == false)
            {
                Selected += (int)Mathf.Ceil(context.ReadValue<Vector2>().y);

                if (Selected < -1)
                    Selected = items.Length - 1;
                else if (Selected >= items.Length)
                    Selected = -1;
            }
        }

        private InteractionContext GetNeededContext()
        {
            return new()
            {
                Player = interactionSystem.PlayerContext
            };
        }
    }
}
