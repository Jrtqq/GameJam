using BlueBeard.Player.ItemInteraction;
using BlueBeard.Player.Movement;
using BlueBeard.Player.Scales;
using UnityEngine;

namespace BlueBeard.Management.Contexts
{
    public class PlayerContext : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private new Transform camera;
        [field:SerializeField] public ScaleController ScaleController { get; private set; }
        [field: SerializeField] public InteractionSystem InteractionSystem { get; private set; }

        public Vector3 Position => player.position;
        public Transform CameraTransform => camera;

        public void DisablePlayer()
        {
            player.GetComponent<PlayerMover>().enabled = false;
            player.GetComponent<InteractionSystem>().enabled = false;
        }
    }
}