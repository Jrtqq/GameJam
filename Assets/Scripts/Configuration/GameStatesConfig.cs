using UnityEngine;

namespace BlueBeard.Congiguration
{
    [CreateAssetMenu(fileName = "GameStatesConfig", menuName = "Configuration/Game States Config")]
    public class GameStatesConfig : ScriptableObject
    {
        public float IntroIdlingTime;

        public float ExplorationTime;

        public Vector3 DedStartingPosition;
        public Vector3 DedTargetPosition;
        public float DedSpeed;
        public float DedDeathDistance;
        public float HideDuration;

        public float DeadHeadY;
    }
}
