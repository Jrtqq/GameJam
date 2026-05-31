using BlueBeard.Congiguration;
using BlueBeard.DialogSystem;
using BlueBeard.Effects;
using BlueBeard.Items;
using BlueBeard.Items.System;
using BlueBeard.Management.Contexts;
using BlueBeard.Rooms;
using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public class IntroState : IGameState
    {
        private GameStatesConfig config;

        private float gameStartTime;

        public IntroState(GameStatesConfig config)
        {
            this.config = config;
        }

        public void OnEnter()
        {
            foreach (Door door in DoorsContext.Instance.GetStorageDoors())
            {
                door.SetInteractionEnabled(false);
            }

            gameStartTime = Time.time + config.IntroIdlingTime;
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
            if (Time.time > gameStartTime)
            {
                gameStartTime = float.MaxValue;

                EffectsManager.Instance.IntroHint();

                foreach (Door door in DoorsContext.Instance.GetStorageDoors())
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
                StorageRooms.Instance.ActivateRandomStorage(d.DoorConnection);
                GameFlowController.Instance.SwitchState<ExplorationState>();
            }
        }
    }
}