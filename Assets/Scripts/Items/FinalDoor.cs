using BlueBeard.Items.System;
using BlueBeard.Management;
using BlueBeard.Management.GameStates;
using System;
using System.Collections;
using UnityEngine;

namespace BlueBeard.Items
{
    public class FinalDoor : MonoBehaviour, IActivatable
    {
        public event Action<object> Triggered;

        public void Interact()
        {
            Triggered?.Invoke(this);
        }
    }
}
