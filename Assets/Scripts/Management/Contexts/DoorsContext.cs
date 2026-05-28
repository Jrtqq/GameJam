using BlueBeard.Items;
using BlueBeard.Items.System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BlueBeard.Management.Contexts
{
    public class DoorsContext : MonoBehaviour
    {
        [SerializeField] private GameObject[] doorsObjects;

        private Door[] doors;

        [field:SerializeField] public Door SafeDoor { get; private set; }

        private void Awake()
        {
            doors = new Door[doorsObjects.Length];

            for (int i = 0; i < doorsObjects.Length; i++)
            {
                doors[i] = doorsObjects[i].GetComponentInChildren<Door>();
            }
        }

        public IEnumerable<Door> GetStorageDoors()
        {
            return doors.OfType<Door>();
        }
    }
}