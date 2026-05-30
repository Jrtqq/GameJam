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
        [SerializeField] private GameStatesConfig config;
        [SerializeField] private DoorsContext doorsContext;
        [SerializeField] private StorageRooms storageRooms;
        [SerializeField] private PlayerContext playerContext;
        [SerializeField] private CrowdVoice crowdController;
        [SerializeField] private ExploreTimer timer;

        private IGameState[] states;

        private IGameState current;

        private void Awake()
        {
            states = new IGameState[5]
            {
                new IntroState(this, storageRooms, config, doorsContext),
                new IdleState(this, storageRooms, doorsContext),
                new ExplorationState(this, crowdController, timer, config),
                new HidingState(this, config, playerContext, doorsContext),
                new LoseState(this, config, playerContext)
            };
        }

        private void Start()
        {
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
    }
}
