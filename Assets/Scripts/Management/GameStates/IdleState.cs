using BlueBeard.DialogSystem;
using BlueBeard.Items;
using BlueBeard.Items.System;
using BlueBeard.Management.Contexts;
using BlueBeard.Rooms;
using System;
using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public class IdleState : IGameState
    {

        public IdleState()
        {
        }

        public void OnEnter()
        {
            DoorsContext.Instance.RemoveRandomDoor();
            StorageRooms.Instance.DeactivateCurrent();

            foreach (Door door in DoorsContext.Instance.GetStorageDoors())
            {
                door.CloseManully();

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
