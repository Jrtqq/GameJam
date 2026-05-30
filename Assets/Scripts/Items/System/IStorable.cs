using BlueBeard.Player.ItemInteraction;
using System;

namespace BlueBeard.Items.System
{
    public interface IStorable : IInteractable
    {
        InventoryItemInfo GetInfo();
        IStorable Take();
        void Throw();
        void Use();
    }
}