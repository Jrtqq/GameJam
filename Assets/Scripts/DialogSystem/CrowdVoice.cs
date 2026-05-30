using BlueBeard.Management.Contexts;
using BlueBeard.Management.GameStates;
using BlueBeard.Rooms;
using UnityEngine;

namespace BlueBeard.DialogSystem
{
    public class CrowdVoice : MonoBehaviour
    {
        [SerializeField] private PlayerContext playerContext;
        [SerializeField] private StorageRooms storageRooms;
        [SerializeField] private ExploreTimer timer;

        [SerializeField] private int onStorageOpenSpeakerCount = 5;
        [SerializeField] private float exitRoomHint = 0.5f;
        [SerializeField] private float hurryHint = 0.2f;
        [SerializeField] private float hideHint = 0.017f;

        private Transform crowdParent;

        private int playerLeftRoomCount = 0;
        private bool wasHurryHint = false;
        private bool wasHideHint = false;

        private int loop = 0;

        private void OnEnable()
        {
            storageRooms.Activated += OnStorageStateChanged;
            playerContext.RoomChanged += OnPlayerChangedRoom;
        }

        private void OnDisable()
        {
            storageRooms.Activated -= OnStorageStateChanged;
            playerContext.RoomChanged -= OnPlayerChangedRoom;
        }

        private void OnStorageStateChanged(bool value)
        {
            if (value)
            {
                timer.Tick += SecondPassed;
                crowdParent = storageRooms.Current.CrowdParent;

                int speakers = Mathf.Clamp(onStorageOpenSpeakerCount, 0, crowdParent.childCount);

                for (int i = 0; i < speakers; i++)
                {
                    crowdParent.GetChild(Random.Range(0, crowdParent.childCount)).GetComponent<TalkingItem>().Speak(EventForSpeaking.StorageOpened);
                }
            }
            else
            {
                ResetSelf();
            }
        }

        private void OnPlayerChangedRoom(RoomType room)
        {
            if (crowdParent == null || crowdParent.childCount <= 0)
                return;

            if (room == RoomType.None
                && timer.Evaluated / timer.Target < exitRoomHint
                && playerLeftRoomCount < 1
                && loop < 2)
            {
                crowdParent.GetChild(Random.Range(0, crowdParent.childCount)).GetComponent<TalkingItem>().Speak(EventForSpeaking.PlayerLeftRoom);

                playerLeftRoomCount++;
            }
        }

        private void ResetSelf()
        {
            playerLeftRoomCount = 0;
            crowdParent = null;
            timer.Tick -= SecondPassed;
            wasHideHint = false;
            wasHurryHint = false;

            loop++;
        }

        private void SecondPassed(float remainingPercentage)
        {
            if (crowdParent == null || crowdParent.childCount <= 0)
                return;

            if (wasHideHint == false && remainingPercentage < hideHint)
            {
                crowdParent.GetChild(Random.Range(0, crowdParent.childCount)).GetComponent<TalkingItem>().Speak(EventForSpeaking.TimeOut);
                wasHideHint = true;
            }
            else if (wasHurryHint == false && remainingPercentage < hurryHint)
            {
                crowdParent.GetChild(Random.Range(0, crowdParent.childCount)).GetComponent<TalkingItem>().Speak(EventForSpeaking.LowTimer);
                wasHurryHint = true;
            }
        }
    }
}