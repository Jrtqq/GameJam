using BlueBeard.Management.GameStates;
using System;
using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public class ExploreTimer : MonoBehaviour
    {
        [SerializeField] private float tickLength;

        public float Evaluated { get; private set; }
        public float Target { get; private set; }
        public float Remaining => 1 - Evaluated / Target;

        public event Action Reached;
        public event Action<float> Tick;

        private float nextTickTime = 0;

        private void Update()
        {
            if (Evaluated < Target)
            {
                Evaluated += Time.deltaTime;

                if (Time.time > nextTickTime)
                {
                    Tick?.Invoke(Remaining);
                    nextTickTime = Time.time + tickLength;
                }
            }
            else
            {
                Reached?.Invoke();
            }
        }

        public void ResetSelf(float target)
        {
            Evaluated = 0;
            Target = target;
        }
    }
}
