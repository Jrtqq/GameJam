using UnityEngine;

namespace BlueBeard.Items.Billboarding
{
    public class Billboard : MonoBehaviour
    {
        [SerializeField] private bool lockY;

        private new Transform camera;

        private void Awake()
        {
            camera = Camera.main.transform;
        }

        private void LateUpdate()
        {
            Vector3 lookPos = camera.transform.position;
            lookPos.y = lockY ? transform.position.y : lookPos.y;

            transform.LookAt(lookPos);
        }
    }
}