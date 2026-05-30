using BlueBeard.Player.ItemInteraction;
using BlueBeard.Player.Movement;
using BlueBeard.Player.Scales;
using BlueBeard.Rooms;
using System;
using UnityEngine;

namespace BlueBeard.Management.Contexts
{
    public class PlayerContext : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private new Transform camera;
        [field: SerializeField] public PlayerMover Mover { get; private set; }
        [field:SerializeField] public ScaleController ScaleController { get; private set; }
        [field: SerializeField] public InteractionSystem InteractionSystem { get; private set; }

        public Vector3 Position => player.position;
        public Transform CameraTransform => camera;
        public RoomType CurrentRoom { get { return currentRoom; } set { currentRoom = value; RoomChanged?.Invoke(value); } }

        public event Action<RoomType> RoomChanged;

        private RoomType currentRoom = RoomType.None;

        public void DisablePlayer()
        {
            player.GetComponent<PlayerMover>().enabled = false;
            player.GetComponent<InteractionSystem>().enabled = false;
        }
    }
}