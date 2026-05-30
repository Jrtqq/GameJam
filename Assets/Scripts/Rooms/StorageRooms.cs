using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;

namespace BlueBeard.Rooms
{
    public class StorageRooms : MonoBehaviour
    {
        public Room Current => rooms[currentIndex];

        public event Action<bool> Activated;

        private List<Room> rooms;
        private int currentIndex = -1;

        private void Awake()
        {
            rooms = GetComponentsInChildren<Room>(true).ToList();
        }

        public void ActivateRandomStorage(Transform doorConnection)
        {
            if (rooms.Count > 0)
            {
                currentIndex = UnityEngine.Random.Range(0, rooms.Count);

                Current.gameObject.SetActive(true);
                Current.transform.rotation = doorConnection.rotation;
                Current.transform.position = doorConnection.position + (Current.transform.position - Current.RoomConnectionPosition);

                Activated?.Invoke(true);
            }
        }

        public void DeactivateCurrent()
        {
            if (currentIndex < 0 || currentIndex >= rooms.Count)
                return;

            Destroy(Current.gameObject);
            rooms.RemoveAt(currentIndex);

            currentIndex = -1;
            Activated?.Invoke(false);
        }
    }
}
