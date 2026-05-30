using BlueBeard.Player.ItemInteraction;
using System;

namespace BlueBeard.Items.System
{
    public interface IStorable : IInteractable
    {
        InventoryItemInfo GetInfo();
        IStorable Take(InteractionContext ctx);
        void Throw(InteractionContext ctx);
        void Use(InteractionContext ctx);
    }
}