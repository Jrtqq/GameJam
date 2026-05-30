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
        private GameFlowController controller;
        private DoorsContext doors;
        private StorageRooms storageRooms;

        public IdleState(GameFlowController controller, StorageRooms storageRooms, DoorsContext doors)
        {
            this.controller = controller;
            this.storageRooms = storageRooms;
            this.doors = doors;
        }

        public void OnEnter()
        {
            doors.RemoveRandomDoor();
            storageRooms.DeactivateCurrent();

            foreach (Door door in doors.GetStorageDoors())
            {
                door.CloseManully();

                door.Triggered += OnDoorTriggered;
            }
        }

        public void OnExit()
        {
            foreach (Door door in doors.GetStorageDoors())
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
                storageRooms.ActivateRandomStorage(d.DoorConnection);
                controller.SwitchState<ExplorationState>();
            }
        }
    }
}
