using BlueBeard.Items.System;
using BlueBeard.Management.Contexts;
using BlueBeard.Player.ItemInteraction;
using BlueBeard.Player.Scales;
using System;
using UnityEngine;

namespace BlueBeard.Items
{
    public class EmotionalItem : MonoBehaviour, IActivatable
    {
        [Header("Add stats")]
        [SerializeField] private float amount;
        [SerializeField] private Scales type;

        public event Action<object> Triggered;

        public void Interact()
        {
            PlayerContext.Instance.ScaleController.Add(type, amount);

            Triggered?.Invoke(this);
        }
    }
}