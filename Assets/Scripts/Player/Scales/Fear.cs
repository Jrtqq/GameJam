using BlueBeard.Management;
using BlueBeard.Management.GameStates;
using System;
using UnityEngine;

namespace BlueBeard.Player.Scales
{
    public class Fear : IScale
    {
        private float maxDeterminationReduce = 0.5f;

        public float _value = 0;
        private ScaleController controller;

        public event Action<float> Changed;

        public float Value
        {
            get
            {
                return _value - Mathf.Min(maxDeterminationReduce * controller.Determination.Value, _value);
            }
            set
            {
                _value = Mathf.Clamp(value, 0, 1);
                Changed?.Invoke(Value);
            }
        }

        public Fear(ScaleController controller)
        {
            this.controller = controller;
        }
    }
}