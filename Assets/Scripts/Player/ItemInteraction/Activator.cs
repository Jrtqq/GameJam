using BlueBeard.Items.System;
using BlueBeard.Management.Contexts;
using BlueBeard.Player.Input;
using BlueBeard.Player.Scales;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

//Note: this script assumes that the Activator object can only touch with an InteractablePickupZone in Collision layer matrix

namespace BlueBeard.Player.ItemInteraction
{
    /// <summary>
    /// Make sure a hierarchy of interactable object is corrent by summary in IInteractable script.
    /// </summary>

    [Serializable]
    public class Activator
    {
        [SerializeField] private InputController inputController;

        private InteractionSystem interactionSystem;

        public void Init(InteractionSystem system)
        {
            interactionSystem = system;
        }

        public void OnEnable()
        {
            inputController.TryInit();

            inputController.Input.Player.Interact.performed += OnInteractButton;
        }

        public void OnDisable()
        {
            inputController.Input.Player.Interact.performed -= OnInteractButton;
        }

        private void OnInteractButton(InputAction.CallbackContext context)
        {
            if (interactionSystem.Pointed != null && interactionSystem.Pointed is IActivatable)
            {
                (interactionSystem.Pointed as IActivatable).Interact(GetNeededContext());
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