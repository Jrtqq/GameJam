using BlueBeard.Items.System;
using BlueBeard.Player.ItemInteraction;
using UnityEngine;

namespace BlueBeard.Items
{
    public class ActivatableItem : MonoBehaviour, IActivatable
    {
        public void Interact(InteractionContext ctx)
        {
            Debug.Log("doiung stuff!!");
        }
    }
}
