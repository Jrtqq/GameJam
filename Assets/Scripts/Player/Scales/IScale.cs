using System;
using UnityEngine;

namespace BlueBeard.Player.Scales
{
    public interface IScale
    {
        public float Value { get; set; }

        public event Action<float> Changed;
    }

    public enum Scales
    {
        Fear,
        Compassion,
        Determination
    }
}