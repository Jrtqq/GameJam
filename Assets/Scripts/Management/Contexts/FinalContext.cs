using BlueBeard.Items;
using BlueBeard.Management.Contexts;
using BlueBeard.NPC;
using BlueBeard.Rooms;
using UnityEngine;

public class FinalContext : MonoBehaviour
{
    public static FinalContext Instance;

    [SerializeField] private Door safeDoor;
    [SerializeField] private GameObject safeEntrance;
    [SerializeField] private GameObject safeWall;
    [SerializeField] private FinalDiary diary;
    [SerializeField] private Transform chestLocation;
    [SerializeField] private Transform chest;
    [SerializeField] private ChestNpc chestNpc;
    [SerializeField] private FinalChestState finalChestNpc;

    public void Init()
    {
        if (Instance != null)
        {
            Destroy(Instance.gameObject);
            Debug.LogWarning("Singleton instance destroyed.");
        }

        Instance = this;
    }

    public void SetupFinal()
    {
        diary.gameObject.SetActive(true);

        PlayerContext.Instance.RoomChanged += OnPlayerChangeRoom;
        safeDoor.Triggered += OnSafeDoorOpened;
    }

    private void OnPlayerChangeRoom(RoomType room)
    {
        if (room == RoomType.None)
        {
            safeEntrance.SetActive(false);
            safeWall.SetActive(true);
        }

        PlayerContext.Instance.RoomChanged -= OnPlayerChangeRoom;
    }

    private void OnSafeDoorOpened(object _)
    {
        chest.position = chestLocation.position;
        chestNpc.enabled = false;
        finalChestNpc.enabled = true;

        safeDoor.Triggered -= OnSafeDoorOpened;
    }
}
