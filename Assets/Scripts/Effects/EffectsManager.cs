using BlueBeard.Management;
using BlueBeard.Management.GameStates;
using System.Collections;
using UnityEngine;

namespace BlueBeard.Effects
{
    public class EffectsManager : MonoBehaviour
    {
        public static EffectsManager Instance;

        [Header("Lighting")]
        [SerializeField] private Lamp mainRoomLamp;
        [SerializeField] private Lamp safeRoomLamp;

        [Header("Fog")]
        [SerializeField] private float defaultFog;
        [SerializeField] private float hidingFog;
        [SerializeField] private float fogChangeTime;

        private Coroutine fogChanging;

        private void OnEnable()
        {
            GameFlowController.Instance.StateChanged += OnGameStateChanged;
        }

        private void OnDisable()
        {
            GameFlowController.Instance.StateChanged -= OnGameStateChanged;
        }

        public void Init()
        {
            if (Instance != null)
            {
                Destroy(Instance.gameObject);
                Debug.Log("Singleton instance destroyed.");
            }

            Instance = this;
        }

        public void IntroHint()
        {
            safeRoomLamp.Deactivate();
            mainRoomLamp.Activate(true);
        }

        private void OnGameStateChanged(IGameState state)
        {
            switch (state)
            {
                case IntroState:
                    OnIntroGameState();
                    break;
                case IdleState:
                    OnIdleGameState();
                    break;
                case ExplorationState:
                    OnExploreGameState();
                    break;
                case HidingState:
                    OnHidingGameState();
                    break;
                case FinalState:
                    OnFinalGameState();
                    break;
            }
        }

        private void OnIntroGameState()
        {

        }

        private void OnIdleGameState()
        {
            mainRoomLamp.Activate(true);
            safeRoomLamp.Activate();

            fogChanging = StartCoroutine(ChangeFog(defaultFog));
        }

        private void OnExploreGameState()
        {

        }

        private void OnHidingGameState()
        {
            mainRoomLamp.Deactivate();
            safeRoomLamp.Deactivate();

            fogChanging = StartCoroutine(ChangeFog(hidingFog));
        }

        private void OnFinalGameState()
        {
            mainRoomLamp.Activate(true);
            safeRoomLamp.Activate();
        }

        private IEnumerator ChangeFog(float target)
        {
            float t = 0;

            while (t < fogChangeTime)
            {
                RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, target, t / fogChangeTime);

                t += Time.deltaTime;
                yield return null;
            }

            RenderSettings.fogDensity = target;
        }
    }
}