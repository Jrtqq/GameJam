using BlueBeard.Player.ItemInteraction;
using System;

namespace BlueBeard.Items.System
{
    public interface IActivatable : IInteractable
    {
        void Interact(InteractionContext ctx);
    }
}