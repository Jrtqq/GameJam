using BlueBeard.Management.Contexts;
using UnityEngine;

namespace BlueBeard.Rooms
{
    [RequireComponent(typeof(Collider))]
    public class Room : MonoBehaviour
    {
        [SerializeField] private AudioSource music;
        [SerializeField] private Transform talkingItemsParent;
        [SerializeField] private Transform roomConnection;
        [field: SerializeField] public RoomType Type { get; private set; }

        public Vector3 RoomConnectionPosition => roomConnection.position;
        public Transform CrowdParent => talkingItemsParent;
        public AudioSource Music => music;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                PlayerContext.Instance.CurrentRoom = Type;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player") && PlayerContext.Instance.CurrentRoom == Type)
            {
                PlayerContext.Instance.CurrentRoom = RoomType.None;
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
