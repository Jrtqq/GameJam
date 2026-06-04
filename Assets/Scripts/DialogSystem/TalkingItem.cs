using BlueBeard.Items.System;
using BlueBeard.Management.GameStates;
using BlueBeard.Rooms;
using System;
using UnityEngine;

namespace BlueBeard.DialogSystem
{
    public class TalkingItem : MonoBehaviour
    {
        private const float Cooldown = 3;
        private const float IdleTalkChance = 0.0001f;
        private const float IdlePhrasesStart = 0.03f;
        private const float IdlePhrasesEnd = 0.8f;

        
        [Tooltip("On actions that return bool value, defining what type of action was performed (like picked up or dropped) method will split this array in half. First half will be used with true value, second - with false.")]
        [SerializeField] private string[] interactedPhrases;
        [SerializeField] private string[] idlePhrases;

        [field: SerializeField] public string OnStorageOpened { get; private set; }
        [field: SerializeField] public string OnSafeRoom { get; private set; }
        [field: SerializeField] public string OnPlayerLeftRoom { get; private set; }
        [field:SerializeField] public string OnLowTimer { get; private set; }
        [field:SerializeField] public string OnTimeOut { get; private set; }

        private new Transform transform;
        private float canSpeakTime = 0;
        private bool inSafeRoom = false;

        public bool CanSpeak => Time.time > canSpeakTime;

        private void Awake()
        {
            transform = base.transform;
        }

        private void OnEnable()
        {
            if (TryGetComponent(out IInteractable item))
            {
                item.Triggered += OnInteractingItemTriggered;
            }
        }

        private void OnDisable()
        {
            if (TryGetComponent(out IInteractable item))
            {
                item.Triggered -= OnInteractingItemTriggered;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Room room) && room.Type == RoomType.Safe)
            {
                transform.parent = room.transform;
                inSafeRoom = true;
                Speak(EventForSpeaking.SafeRoomRelocation);
            }
        }

        private void Update()
        {
            if (inSafeRoom == false
                && 1 - ExploreTimer.Instance.Remaining > IdlePhrasesStart 
                && 1 - ExploreTimer.Instance.Remaining < IdlePhrasesEnd 
                && idlePhrases.Length > 0
                && UnityEngine.Random.value <= IdleTalkChance)
            {
                TrySpeak(idlePhrases[UnityEngine.Random.Range(0, idlePhrases.Length)]);
            }
        }

        public bool TrySpeak(string text)
        {
            if (CanSpeak)
            {
                TextVisuilizer.Instance.Send(text, transform);
                canSpeakTime = Time.time + Cooldown;

                return true;
            }

            return false;
        }

        public void Speak(EventForSpeaking @event)
        {
            switch (@event)
            {
                case EventForSpeaking.StorageOpened:
                    TextVisuilizer.Instance.Send(OnStorageOpened, transform);
                    OnStorageOpened = null;
                    break;
                case EventForSpeaking.PlayerLeftRoom:
                    TextVisuilizer.Instance.Send(OnPlayerLeftRoom, transform);
                    OnPlayerLeftRoom = null;
                    break;
                case EventForSpeaking.LowTimer:
                    TextVisuilizer.Instance.Send(OnLowTimer, transform);
                    OnLowTimer = null;
                    break;
                case EventForSpeaking.TimeOut:
                    TextVisuilizer.Instance.Send(OnTimeOut, transform);
                    OnTimeOut = null;
                    break;
                case EventForSpeaking.SafeRoomRelocation:
                    TextVisuilizer.Instance.Send(OnSafeRoom, transform);
                    OnSafeRoom = null;
                    break;
            }

            canSpeakTime = Time.time + Cooldown;
        }

        private void OnInteractingItemTriggered(object item)
        {
            if (item is IActivatable)
            {
                TextVisuilizer.Instance.Send(interactedPhrases[UnityEngine.Random.Range(0, idlePhrases.Length)], transform);
                canSpeakTime = Time.time + Cooldown;
            }
            else if (item is bool v && interactedPhrases.Length > 1)
            {
                Span<string> half = v
                    ? interactedPhrases.AsSpan(0, interactedPhrases.Length / 2) 
                    : interactedPhrases.AsSpan(interactedPhrases.Length / 2);

                TextVisuilizer.Instance.Send(half[UnityEngine.Random.Range(0, half.Length)], transform);
                canSpeakTime = Time.time + Cooldown;
            }
        }
    }

    public enum EventForSpeaking
    {
        StorageOpened,
        PlayerLeftRoom,
        LowTimer,
        TimeOut,
        SafeRoomRelocation
    }
}
