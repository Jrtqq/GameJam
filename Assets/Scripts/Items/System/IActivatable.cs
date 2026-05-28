using BlueBeard.Player.ItemInteraction;

namespace BlueBeard.Items.System
{
    public interface IActivatable : IInteractable
    {
        void Interact(InteractionContext ctx);
    }
}