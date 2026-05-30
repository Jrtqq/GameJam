using BlueBeard.Player.Input;
using BlueBeard.Player.Scales.Effects;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BlueBeard.Player.Movement
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMover : MonoBehaviour
    {
        [Header("Technical")]
        [SerializeField] private new Transform transform;
        [SerializeField] private new Transform camera;
        [SerializeField] private LayerMask walkableMask;

        [Header("Parameters")]
        [SerializeField] private float speed = 12;
        [SerializeField] private float speedDebuff = 6;
        [SerializeField] private float moveLerpRatio = 0.2f;
        [SerializeField] private float jumpForce = 3;
        [SerializeField] private float sensitivity = 0.7f;
        [SerializeField] private float coyoteTime = 0.3f;

        private CharacterController controller;

        private float groundCastLength = 2.3f;
        private float timeSinceGrounded = 0;

        private Vector3 verticalVelocity = Vector3.zero;
        private Vector3 horizontalVelocity = Vector3.zero;
        private float pitch = 0;

        private InputActions.PlayerActions Input => InputController.Instance.Input.Player;

        private void Awake()
        {
            if (transform == null)
                transform = base.transform;
            if (camera == null)
                camera = transform.GetChild(0).transform;

            controller = GetComponent<CharacterController>();
        }

        private void OnEnable()
        {
            Input.Jump.performed += OnJump;
        }

        private void OnDisable()
        {
            Input.Jump.performed -= OnJump;
        }

        private void Update()
        {
            RotateAndLook(Input.Look.ReadValue<Vector2>());
            HandleMovement();
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (controller.isGrounded 
                || timeSinceGrounded < coyoteTime 
                || Physics.SphereCast(new Ray(transform.position, Vector3.down), controller.radius, groundCastLength, walkableMask))
            {
                verticalVelocity += Vector3.up * jumpForce;
                timeSinceGrounded = coyoteTime;
            }
        }

        private void RotateAndLook(Vector2 delta)
        {
            transform.localRotation *= Quaternion.Euler(delta.x * sensitivity * Vector3.up);

            pitch -= delta.y * sensitivity;
            pitch = Mathf.Clamp(pitch, -89f, 89f);

            camera.localRotation = Quaternion.Euler(pitch, 0f, 0);
        }

        private void HandleMovement()
        {
            Vector3 move = Input.Move.ReadValue<Vector2>() * (speed - speedDebuff * FearValueProxy.IntensityValue);
            move = transform.forward * move.y + transform.right * move.x;

            if (controller.isGrounded && verticalVelocity.y < 0)
            {
                verticalVelocity = Vector3.down;

                timeSinceGrounded = 0;
            }
            else
            {
                verticalVelocity += Physics.gravity * Time.deltaTime;

                timeSinceGrounded += Time.deltaTime;
            }

            horizontalVelocity = Vector3.Lerp(horizontalVelocity, move, moveLerpRatio);

            controller.Move((verticalVelocity + horizontalVelocity) * Time.deltaTime);
        }
    }
}
