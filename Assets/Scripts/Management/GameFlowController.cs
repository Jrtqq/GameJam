using System.Linq;
using UnityEngine;
using BlueBeard.Management.GameStates;
using BlueBeard.Management.Contexts;
using BlueBeard.Congiguration;
using BlueBeard.DialogSystem;
using BlueBeard.Rooms;

namespace BlueBeard.Management
{
    public class GameFlowController : MonoBehaviour
    {
        public static GameFlowController Instance;

        [SerializeField] private GameStatesConfig config;

        private IGameState[] states;

        private IGameState current;

        private void Start()
        {
            states = new IGameState[5]
            {
                new IntroState(config),
                new IdleState(),
                new ExplorationState(config),
                new HidingState(config),
                new LoseState(config)
            };

            SwitchState<IntroState>();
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

            Debug.Log(current.GetType());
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
