using BlueBeard.Rooms;
using UnityEngine;

namespace BlueBeard.Management.Contexts
{
    public class RoomsContext : MonoBehaviour
    {
        [SerializeField] private SafeRoom safe;

        public SafeRoom Safe => safe;
    }
}