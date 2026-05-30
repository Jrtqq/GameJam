using UnityEngine;

namespace BlueBeard.Player.Input
{
    [DefaultExecutionOrder(-100)]
    public class InputController : MonoBehaviour
    {
        public static InputController Instance;

        public InputActions Input { get; private set; }

        private void OnEnable()
        {
            Input.Enable();
        }

        private void OnDisable()
        {
            Input.Disable();
        }

        public void Init()
        {
            if (Instance != null)
            {
                Destroy(Instance);
                Debug.LogWarning("Singleton instance destoyed.");
            }

            Instance = this;

            Input = new();
        }
    }
}