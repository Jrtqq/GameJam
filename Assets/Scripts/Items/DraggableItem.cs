using BlueBeard.Items.System;
using BlueBeard.Player.ItemInteraction;
using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace BlueBeard.Items
{
    [RequireComponent(typeof(Rigidbody))]
    public class DraggableItem : MonoBehaviour, IDraggable
    {
        [SerializeField] private new Rigidbody rigidbody;

        public event Action<object> Triggered;

        public void PickUp(InteractionContext ctx)
        {
            Triggered?.Invoke(true);
        }

        public void Drop(InteractionContext ctx)
        {
            Triggered?.Invoke(false);
        }

        public Rigidbody GetRigidbody() => rigidbody;
    }
}