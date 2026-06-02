using BlueBeard.DialogSystem;
using BlueBeard.Effects;
using BlueBeard.Items;
using BlueBeard.Management.Contexts;
using BlueBeard.Management.GameStates;
using BlueBeard.Player.Input;
using BlueBeard.Rooms;
using UnityEngine;

namespace BlueBeard.Management
{
    [DefaultExecutionOrder(-100)]
    public class Bootstrapper : MonoBehaviour
    {
        [SerializeField] private InputController input;
        [SerializeField] private DoorsContext doors;
        [SerializeField] private EffectsManager effects;
        [SerializeField] private GameFlowController manager;
        [SerializeField] private PlayerContext player;
        [SerializeField] private FinalContext finalContext;
        [SerializeField] private StorageRooms storageRooms;
        [SerializeField] private TextVisuilizer textDrawer;
        [SerializeField] private CrowdVoice crowd;
        [SerializeField] private ExploreTimer timer;
        [SerializeField] private Keys keys;
        [SerializeField] private Ded ded;

        private void Awake()
        {
            input.Init();
            doors.Init();
            effects.Init();
            manager.Init();
            player.Init();
            finalContext.Init();
            storageRooms.Init();
            textDrawer.Init();
            crowd.Init();
            timer.Init();
            keys.Init();
            ded.Init();
        }

        //private void OnDestroy()
        //{
        //    DoorsContext.Instance = null;
        //    EffectsManager.Instance = null;
        //    GameFlowController.Instance = null;
        //    PlayerContext.Instance = null;
        //    StorageRooms.Instance = null;
        //    TextVisuilizer.Instance = null;
        //    CrowdVoice.Instance = null;
        //    ExploreTimer.Instance = null;
        //    Keys.Instance = null;
        //    Ded.Instance = null;
        //    InputController.Instance = null;
        //}
    }
}
