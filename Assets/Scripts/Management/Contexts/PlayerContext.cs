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
        public static PlayerContext Instance;

        [SerializeField] private Transform player;
        [SerializeField] private new Transform camera;
        [field: SerializeField] public PlayerMover Mover { get; private set; }
        [field:SerializeField] public ScaleController ScaleController { get; private set; }
        [field: SerializeField] public InteractionSystem InteractionSystem { get; private set; }
        [field: SerializeField] public Light Light { get; private set; }

        public Vector3 Position => player.position;
        public Quaternion Rotation => player.rotation;
        public Transform CameraTransform => camera;
        public RoomType CurrentRoom { get { return currentRoom; } set { currentRoom = value; RoomChanged?.Invoke(value); } }

        public event Action<RoomType> RoomChanged;

        private RoomType currentRoom = RoomType.None;

        public void DisablePlayer()
        {
            player.GetComponent<PlayerMover>().enabled = false;
            player.GetComponent<InteractionSystem>().enabled = false;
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