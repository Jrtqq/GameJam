using BlueBeard.Player.ItemInteraction;
using System;
using UnityEngine;

namespace BlueBeard.Items.System
{
    public interface IDraggable : IInteractable
    {
        Rigidbody GetRigidbody();
        void PickUp();
        void Drop();
    }
}