using BlueBeard.Items.System;
using BlueBeard.Player.ItemInteraction;
using BlueBeard.Player.Scales;
using System;
using UnityEngine;

namespace BlueBeard.Items
{
    public class Door : MonoBehaviour, IActivatable
    {
        [field:SerializeField] public Transform DoorConnection { get; private set; }

        [SerializeField] private new MeshRenderer renderer; //temporary, for testing
        [SerializeField] private new Collider collider;
        [SerializeField] private Collider interactionTrigger;

        public bool Opened { get; private set; } = false;

        public event Action<object> Triggered;

        public void Interact(InteractionContext ctx)
        {
            if (Opened == false)
                Open();
            else
                Close();

            Triggered?.Invoke(this);
        }

        public void OpenManully()
        {
            Open();
        }

        public void CloseManully()
        {
            Close();
        }

        public void SetInteractionEnabled(bool value)
        {
            interactionTrigger.enabled = value;
        }

        private void Open()
        {
            renderer.enabled = false;
            collider.enabled = false;

            Opened = true;
        }

        private void Close()
        {
            renderer.enabled = true;
            collider.enabled = true;

            Opened = false;
        }
    }
}
