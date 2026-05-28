using UnityEngine;

namespace BlueBeard.Management.GameStates
{
    public interface IGameState
    {
        public void OnEnter();
        public void OnExit();
        public void OnUpdate();
    }
}
