using BlueBeard.Items.System;
using BlueBeard.Management;
using BlueBeard.Management.GameStates;
using System;
using UnityEngine;

namespace BlueBeard.Items
{
    public class FinalDoor : MonoBehaviour, IActivatable
    {
        [SerializeField] private new Renderer renderer; //temporary for testing
        [SerializeField] private new Collider collider;

        public event Action<object> Triggered;

        public void Interact()
        {
            if (Keys.Instance.Count >= Keys.KeysToComplete)
            {
                collider.enabled = false;
                renderer.enabled = false;
            }

            Triggered?.Invoke(this);
        }
    }
}
