using System;
using UnityEngine;

namespace BlueBeard.Items
{
    public class Keys : MonoBehaviour
    {
        public const int KeysToComplete = 3;

        public static Keys Instance;

        public int Count { get; private set; }

        public event Action Changed;

        public void Increment()
        {
            Count++;
            Changed?.Invoke();
        }

        public void Init()
        {
            if (Instance != null)
            {
                Destroy(Instance);
                Debug.LogWarning("Singleton instance destroyed");
            }

            Instance = this;
        }
    }
}
