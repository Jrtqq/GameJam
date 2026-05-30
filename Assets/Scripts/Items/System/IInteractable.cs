using System;

namespace BlueBeard.Items.System
{
    public interface IInteractable 
    { 
        public event Action<object> Triggered;
    }
}