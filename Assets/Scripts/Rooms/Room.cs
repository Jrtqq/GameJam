using BlueBeard.Management.Contexts;
using UnityEngine;

namespace BlueBeard.Rooms
{
    [RequireComponent(typeof(Collider))]
    public class Room : MonoBehaviour
    {
        [SerializeField] private Transform talkingItemsParent;
        [SerializeField] private PlayerContext playerContext;
        [SerializeField] private Transform roomConnection;
        [field: SerializeField] public RoomType Type { get; private set; }

        public Vector3 RoomConnectionPosition => roomConnection.position;
        public Transform CrowdParent => talkingItemsParent;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                playerContext.CurrentRoom = Type;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player") && playerContext.CurrentRoom == Type)
            {
                playerContext.CurrentRoom = RoomType.None;
            }
        }
    }

    public enum RoomType
    {
        Storage,
        Safe,
        None
    }
}
