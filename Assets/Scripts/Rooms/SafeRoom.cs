using BlueBeard.Player.Movement;
using UnityEngine;

namespace BlueBeard.Rooms
{
    public class SafeRoom : MonoBehaviour
    {
        /// <summary>
        /// there should be a trigger interactionTriggerZone that detects player presence
        /// </summary>

        public bool IsPlayerInside { get; private set; } = false;

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out PlayerMover _))
            {
                IsPlayerInside = true;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out PlayerMover _))
            {
                IsPlayerInside = false;
            }
        }
    }

}