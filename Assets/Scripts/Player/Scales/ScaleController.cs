using UnityEngine;

namespace BlueBeard.Player.Scales
{
    public class ScaleController : MonoBehaviour
    {
        public Fear Fear { get; private set; }
        public Compassion Compassion { get; private set; }
        public Determination Determination { get; private set; }

        private void Awake()
        {
            Fear = new Fear();
            Compassion = new Compassion();
            Determination = new Determination();
        }

        public void Add(Scales type, float value)
        {
            switch (type)
            {
                case Scales.Fear:
                    Fear.Value += value;
                    Debug.Log(Fear.Value);
                    break;
                case Scales.Compassion:
                    Compassion.Value += value;
                    break;
                case Scales.Determination:
                    Determination.Value += value;
                    break;
            }
        }
    }
}