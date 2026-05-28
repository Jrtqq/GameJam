using BlueBeard.Items;
using BlueBeard.Items.System;
using BlueBeard.Management.Contexts;
using System;
using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public class IdleState : IGameState
    {
        private GameFlowController controller;
        private DoorsContext doors;

        public IdleState(GameFlowController controller, DoorsContext doors)
        {
            this.controller = controller;
            this.doors = doors;
        }

        public void OnEnter()
        {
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

        private void OnDoorTriggered()
        {
            controller.SwitchState<ExplorationState>();
        }
    }
}
