using BlueBeard.Items;
using BlueBeard.Management.Contexts;
using BlueBeard.Rooms;

namespace BlueBeard.Management.GameStates
{
    public class IdleState : IGameState
    {
        public IdleState()
        {
        }

        public void OnEnter()
        {
            GameFlowController.Instance.StartNewLoop();

            foreach (Door door in DoorsContext.Instance.GetStorageDoors())
            {
                door.CloseManully();
                door.SetInteractionEnabled(true);

                door.Triggered += OnDoorTriggered;
            }
        }

        public void OnExit()
        {
            foreach (Door door in DoorsContext.Instance.GetStorageDoors())
            {
                door.Triggered -= OnDoorTriggered;
            }
        }

        public void OnUpdate()
        {
        }

        private void OnDoorTriggered(object door)
        {
            if (door is Door d)
            {
                StorageRooms.Instance.ActivateRandomStorage(d.DoorConnection);
                GameFlowController.Instance.SwitchState<ExplorationState>();
            }
        }
    }
}
