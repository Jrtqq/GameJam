using BlueBeard.Management;
using BlueBeard.Management.Contexts;
using BlueBeard.Management.GameStates;
using BlueBeard.Rooms;
using UnityEngine;

namespace BlueBeard.DialogSystem
{
    public class CrowdVoice : MonoBehaviour
    {
        public static CrowdVoice Instance;

        [SerializeField] private int onStorageOpenSpeakerCount = 5;
        [SerializeField] private float exitRoomHint = 0.5f;
        [SerializeField] private float hurryHint = 0.2f;
        [SerializeField] private float hideHint = 0.017f;

        private Transform crowdParent;

        private int playerLeftRoomCount = 0;
        private bool wasHurryHint = false;
        private bool wasHideHint = false;

        private void OnEnable()
        {
            StorageRooms.Instance.Activated += OnStorageStateChanged;
            PlayerContext.Instance.RoomChanged += OnPlayerChangedRoom;
        }

        private void OnDisable()
        {
            StorageRooms.Instance.Activated -= OnStorageStateChanged;
            PlayerContext.Instance.RoomChanged -= OnPlayerChangedRoom;
        }

        private void OnStorageStateChanged(bool value)
        {
            if (value)
            {
                ExploreTimer.Instance.Tick += SecondPassed;
                crowdParent = StorageRooms.Instance.Current.CrowdParent;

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
                && ExploreTimer.Instance.Evaluated / ExploreTimer.Instance.Target < exitRoomHint
                && playerLeftRoomCount < 1
                && GameFlowController.Instance.LoopCount < 2)
            {
                crowdParent.GetChild(Random.Range(0, crowdParent.childCount)).GetComponent<TalkingItem>().Speak(EventForSpeaking.PlayerLeftRoom);

                playerLeftRoomCount++;
            }
        }

        private void ResetSelf()
        {
            playerLeftRoomCount = 0;
            crowdParent = null;
            ExploreTimer.Instance.Tick -= SecondPassed;
            wasHideHint = false;
            wasHurryHint = false;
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