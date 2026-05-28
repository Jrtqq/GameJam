using UnityEngine;

namespace BlueBeard.Player.Input
{
    public class InputController : MonoBehaviour
    {
        public InputActions Input { get; private set; }

        private bool inited = false;

        private void Awake()
        {
            if (inited == false)
            {
                TryInit();
            }
        }

        private void OnEnable()
        {
            if (inited == false)
                TryInit();
            else
                Input.Enable();
        }

        private void OnDisable()
        {
            if (inited == true)
                Input.Disable();
        }

        public void TryInit()
        {
            if (inited)
                return;

            Input = new();
            Input.Enable();

            inited = true;
        }
    }
}