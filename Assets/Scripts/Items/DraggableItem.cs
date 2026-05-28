using BlueBeard.Items.System;
using BlueBeard.Player.ItemInteraction;
using UnityEngine;

namespace BlueBeard.Items
{
    [RequireComponent(typeof(Rigidbody))]
    public class DraggableItem : MonoBehaviour, IDraggable
    {
        [SerializeField] private new Rigidbody rigidbody;

        public void PickUp(InteractionContext ctx)
        {
            Debug.Log("picked up!!");
        }

        public void Drop(InteractionContext ctx)
        {
            Debug.Log("dropped :(");
        }

        public Rigidbody GetRigidbody() => rigidbody;
    }
}