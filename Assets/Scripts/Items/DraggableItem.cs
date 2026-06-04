using BlueBeard.Items.System;
using System;
using UnityEngine;

namespace BlueBeard.Items
{
    [RequireComponent(typeof(Rigidbody))]
    public class DraggableItem : MonoBehaviour, IDraggable
    {
        [SerializeField] private new Rigidbody rigidbody;

        public event Action<object> Triggered;

        public void PickUp()
        {
            Triggered?.Invoke(true);
        }

        public void Drop()
        {
            Triggered?.Invoke(false);
        }

        public Rigidbody GetRigidbody() => rigidbody;
    }
}