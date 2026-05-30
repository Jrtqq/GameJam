using BlueBeard.Management.GameStates;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;
using static UnityEngine.Rendering.STP;

namespace BlueBeard.Rooms
{
    public class StorageRooms : MonoBehaviour
    {
        public static StorageRooms Instance;

        [SerializeField] private Transform roomsParent;

        public Room Current => rooms[currentIndex];

        public event Action<bool> Activated;

        private List<Room> rooms;
        private int currentIndex = -1;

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

        public void Init()
        {
            if (Instance != null)
            {
                Destroy(Instance);
                UnityEngine.Debug.LogWarning("Singleton instance destoyed.");
            }

            Instance = this;

            rooms = roomsParent.GetComponentsInChildren<Room>(true).ToList();
        }
    }
}
