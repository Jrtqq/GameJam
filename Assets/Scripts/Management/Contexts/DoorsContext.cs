using BlueBeard.Items;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BlueBeard.Management.Contexts
{
    public class DoorsContext : MonoBehaviour
    {
        public static DoorsContext Instance;

        [SerializeField] private List<Transform> storageEntrances;

        private List<Door> doors;

        [field:SerializeField] public Door SafeDoor { get; private set; }

        public IEnumerable<Door> GetStorageDoors()
        {
            return doors.OfType<Door>();
        }

        public void RemoveRandomDoor()
        {
            if (storageEntrances.Count <= 0)
                return;

            int index = Random.Range(0, storageEntrances.Count);

            Destroy(storageEntrances[index].GetChild(0).gameObject);
            storageEntrances[index].GetChild(1).gameObject.SetActive(true);

            doors.RemoveAt(index);
            storageEntrances.RemoveAt(index);
        }

        public void Init()
        {
            if (Instance != null)
            {
                Destroy(Instance);
                Debug.LogWarning("Singleton instance destroyed");
            }

            Instance = this;

            doors = new(storageEntrances.Count);

            for (int i = 0; i < storageEntrances.Count; i++)
            {
                doors.Add(storageEntrances[i].GetComponentInChildren<Door>());
            }
        }
    }
}