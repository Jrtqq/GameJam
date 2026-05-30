using BlueBeard.Items.System;
using BlueBeard.Player.Input;
using JetBrains.Rider.Unity.Editor;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BlueBeard.Player.ItemInteraction
{
    [Serializable]
    public class Dragger
    {
        /// <summary>
        /// There is a contract between Dragger and an Interactable item. EmotionalItem should call Dragger.GetPickedUp() when Dragger requests interaction via Interact()
        /// If item does not support Dragging, then it shouldn't
        /// </summary>

        [Header("Dependencies and stuff")]
        [SerializeField] private Transform cameraTransform;

        [Header("Settings")]
        [SerializeField] private float pickUpDistance;
        [SerializeField] private float forceFactor;
        [SerializeField] private float damping;
        [SerializeField] private float maxItemVelocity;
        [SerializeField] private float maxItemDistance;
        [Header("Scrolling")]
        [SerializeField] private float minDistance;
        [SerializeField] private float maxDistance;
        [SerializeField] private float scrollSpeed;

        private InteractionSystem interactionSystem;
        private Rigidbody currentBody;
        private IDraggable currentItem;
        private float currentDistanceFromCamera;

        public void Init(InteractionSystem system)
        {
            interactionSystem = system;
        }

        public void OnEnable()
        {
            InputController.Instance.Input.Player.Click.started += OnButtonDown;
            InputController.Instance.Input.Player.Click.canceled += OnButtonUp;
            InputController.Instance.Input.Player.Scroll.performed += Scroll;
        }

        public void OnDisable()
        {
            InputController.Instance.Input.Player.Click.started -= OnButtonDown;
            InputController.Instance.Input.Player.Click.canceled -= OnButtonUp;
            InputController.Instance.Input.Player.Scroll.performed -= Scroll;
        }

        public void FixedUpdate()
        {
            if (currentBody == null)
                return;

            Vector3 targetPos = cameraTransform.position + cameraTransform.forward * currentDistanceFromCamera;
            Vector3 delta = targetPos - currentBody.position;

            if ((currentBody.transform.position - cameraTransform.position).sqrMagnitude > maxItemDistance * maxItemDistance)
            {
                DropItem();
                return;
            }

            Vector3 force = delta * forceFactor + (-currentBody.linearVelocity * damping);

            currentBody.AddForce(force, ForceMode.Force);

            currentBody.linearVelocity = Vector3.ClampMagnitude(currentBody.linearVelocity, maxItemVelocity);
        }

        private void OnButtonDown(InputAction.CallbackContext context)
        {
            if (interactionSystem.Pointed != null 
                && interactionSystem.Pointed is IDraggable
                && currentBody == null)
            {
                currentItem = interactionSystem.Pointed as IDraggable;
                currentItem.PickUp();

                currentBody = currentItem.GetRigidbody();
                currentDistanceFromCamera = (currentBody.transform.position - cameraTransform.position).magnitude;
            }
        }

        private void OnButtonUp(InputAction.CallbackContext context)
        {
            if (currentBody != null)
                DropItem();
        }

        private void DropItem()
        {
            Debug.Log(currentItem);

            currentItem.Drop();

            currentBody = null;
            currentItem = null;
        }

        private void Scroll(InputAction.CallbackContext context)
        {
            if (currentBody == null)
                return;

            float value = InputController.Instance.Input.Player.Scroll.ReadValue<Vector2>().y;
            currentDistanceFromCamera = Mathf.Clamp(currentDistanceFromCamera + value * scrollSpeed, minDistance, maxDistance);
        }
    }
}