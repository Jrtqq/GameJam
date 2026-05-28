using System;
using UnityEngine;

namespace BlueBeard.Player.Scales
{
    public class Determination : IScale
    {
        private float _value = 0;

        public event Action<float> Changed;

        public float Value
        {
            get
            {
                return _value;
            }
            set
            {
                _value = Mathf.Clamp(value, 0, 100);
                Changed?.Invoke(_value);
            }
        }
    }
}