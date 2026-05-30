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

            GameFlowController.Instance.StartNewLoop();

            if (GameFlowController.Instance.LoopCount != GameFlowController.MaxLoopCount)
            {
                foreach (Door door in DoorsContext.Instance.GetStorageDoors())
                {
                    door.CloseManully();

                    door.Triggered += OnDoorTriggered;
                }
            }
            else
            {
                DoorsContext.Instance.ActivateFinalDoor();
                DoorsContext.Instance.FinalDoor.Triggered += OnFinalDoorTriggered;
            }
        }

        public void OnExit()
        {
            if (GameFlowController.Instance.LoopCount != GameFlowController.MaxLoopCount)
            {
                foreach (Door door in DoorsContext.Instance.GetStorageDoors())
                {
                    door.Triggered -= OnDoorTriggered;
                }
            }
            else
            {
                DoorsContext.Instance.FinalDoor.Triggered -= OnFinalDoorTriggered;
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

        private void OnFinalDoorTriggered(object door)
        {
            if (door is Door d)
            {
                GameFlowController.Instance.SwitchState<FinalRoomState>();
            }
        }
    }
}
