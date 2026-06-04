using BlueBeard.Items.System;
using BlueBeard.Management;
using BlueBeard.Management.GameStates;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlueBeard.Items
{
    public class FinalDoor : MonoBehaviour, IActivatable
    {
        public event Action<object> Triggered;

        public void Interact()
        {
            Triggered?.Invoke(this);

            SceneManager.LoadScene(5);
        }
    }
}
