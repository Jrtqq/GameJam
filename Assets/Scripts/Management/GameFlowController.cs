using BlueBeard.Congiguration;
using BlueBeard.Management.GameStates;
using System;
using System.Linq;
using UnityEngine;

namespace BlueBeard.Management
{
    public class GameFlowController : MonoBehaviour
    {
        public const int MaxLoopCount = 4;

        public static GameFlowController Instance;

        [SerializeField] private GameStatesConfig config;

        private IGameState[] states;

        private IGameState current;
        private int loopCount;

        public int LoopCount => loopCount;

        public event Action<IGameState> StateChanged;
        public event Action<int> LoopStarted;

        private void Start()
        {
            states = new IGameState[6]
            {
                new IntroState(config),
                new IdleState(),
                new ExplorationState(config),
                new HidingState(config),
                new LoseState(config),
                new FinalState(config)
            };

            SwitchState<IntroState>();

            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        public void Update()
        {
            current?.OnUpdate();
        }

        public void SwitchState<T>() where T : IGameState
        {
            IGameState newState = states.Where(x => x is T).FirstOrDefault();

            if (current == newState)
                return;

            current?.OnExit();
            current = newState;
            current.OnEnter();

            StateChanged?.Invoke(current);
            Debug.Log(current.GetType());
        }

        public void StartNewLoop()
        {
            ++loopCount;
            LoopStarted?.Invoke(loopCount);
        }

        public void Init()
        {
            if (Instance != null)
            {
                Destroy(Instance);
                Debug.LogWarning("Singleton instance destroyed.");
            }

            Instance = this;
        }
    }
}
