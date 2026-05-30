using BlueBeard.Congiguration;
using BlueBeard.DialogSystem;
using BlueBeard.Items;
using BlueBeard.Items.System;
using BlueBeard.Management.Contexts;
using BlueBeard.Rooms;
using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public class IntroState : IGameState
    {
        private GameFlowController controller;
        private DoorsContext doors;
        private GameStatesConfig config;
        private StorageRooms storageRooms;

        private float gameStartTime;

        public IntroState(GameFlowController controller, StorageRooms storageRooms, GameStatesConfig config, DoorsContext doors)
        {
            this.controller = controller;
            this.storageRooms = storageRooms;
            this.doors = doors;
            this.config = config;
        }

        public void OnEnter()
        {
            foreach (Door door in doors.GetStorageDoors())
            {
                door.SetInteractionEnabled(false);
            }

            gameStartTime = Time.time + config.IntroIdlingTime;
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
            if (Time.time > gameStartTime)
            {
                gameStartTime = float.MaxValue;

                //light switching

                foreach (Door door in doors.GetStorageDoors())
                {
                    door.SetInteractionEnabled(true);

                    door.Triggered += OnDoorTriggered;
                }
            }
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