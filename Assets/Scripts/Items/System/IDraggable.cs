using BlueBeard.Player.ItemInteraction;
using UnityEngine;

namespace BlueBeard.Items.System
{
    public interface IDraggable : IInteractable
    {
        Rigidbody GetRigidbody();
        void PickUp(InteractionContext ctx);
        void Drop(InteractionContext ctx);
    }
}