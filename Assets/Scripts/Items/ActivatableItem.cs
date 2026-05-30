using BlueBeard.Items.System;
using BlueBeard.Player.ItemInteraction;
using System;
using UnityEngine;

namespace BlueBeard.Items
{
    public class ActivatableItem : MonoBehaviour, IActivatable
    {
        public event Action<object> Triggered;

        public void Interact(InteractionContext ctx)
        {
            Triggered?.Invoke(this);

            Debug.Log("doiung stuff!!");
        }
    }
}
