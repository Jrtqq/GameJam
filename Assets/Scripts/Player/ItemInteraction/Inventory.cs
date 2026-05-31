using BlueBeard.Items.System;
using BlueBeard.Player.Input;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BlueBeard.Player.ItemInteraction
{
    [Serializable]
    public class Inventory
    {
        [Header("Visualization")]
        [SerializeField] private RectTransform imageTransform;
        [SerializeField] private AnimationCurve pullCurve;
        [SerializeField] private Sprite emptyHandSprite;
        [SerializeField] private float pullDuration;
        [SerializeField] private Vector2 start;
        [SerializeField] private Vector2 end;

        private InteractionSystem interactionSystem;

        private IStorable[] items;
        private int fullness;

        public int Selected { get; private set; } = -1;
        public IStorable[] Items => items;
        public int Length => items.Length;

        public event Action<int> SelectedChanged;
        public event Action<int, Sprite> CellChanged;

        private InputController InputInstance => InputController.Instance;

        private Coroutine handAnimation;

        public void Init(InteractionSystem system)
        {
            interactionSystem = system;

            items = new IStorable[5];
        }

        public void OnEnable()
        {
            InputInstance.Input.Player.Interact.performed += OnInteractButton;
            InputInstance.Input.Player.Scroll.performed += OnScroll;
            InputInstance.Input.Player.Use.performed += UseItem;
            InputInstance.Input.Player.Throw.performed += ThrowItem;
        }

        public void OnDisable()
        {
            InputInstance.Input.Player.Interact.performed -= OnInteractButton;
            InputInstance.Input.Player.Scroll.performed -= OnScroll;
            InputInstance.Input.Player.Use.performed -= UseItem;
            InputInstance.Input.Player.Throw.performed -= ThrowItem;
        }

        private void UseItem(InputAction.CallbackContext context)
        {
            if (Selected >= 0 && Selected < items.Length && items[Selected] != null)
            {
                items[Selected].Use();
            }
        }

        private void ThrowItem(InputAction.CallbackContext context)
        {
            if (Selected >= 0 && Selected < items.Length && items[Selected] != null)
            {
                items[Selected].Throw();
                items[Selected] = null;

                fullness--;

                CellChanged?.Invoke(Selected, null);

                StartHandAnimation();
            }
        }

        private void OnInteractButton(InputAction.CallbackContext context)
        {
            if (interactionSystem.Pointed != null 
                && interactionSystem.Pointed is IStorable
                && fullness < items.Length)
            {
                int freeIndex = Array.IndexOf(items, null);
                IStorable item = interactionSystem.Pointed as IStorable;

                items[freeIndex] = item.Take();
                fullness++;

                CellChanged?.Invoke(freeIndex, item.GetInfo().Sprite);

                if (freeIndex == Selected)
                    StartHandAnimation();
            }
        }

        private void OnScroll(InputAction.CallbackContext context)
        {
            if (InputInstance.Input.Player.Click.IsPressed() == false)
            {
                Sprite previous = Selected != -1 ? items[Selected]?.GetInfo().Sprite : null;

                Selected += (int)Mathf.Ceil(context.ReadValue<Vector2>().y);

                if (Selected < -1)
                    Selected = items.Length - 1;
                else if (Selected >= items.Length)
                    Selected = -1;

                SelectedChanged?.Invoke(Selected);

                
                Sprite current = Selected != -1 ? items[Selected]?.GetInfo().Sprite : null;

                if (current != previous)
                    StartHandAnimation();
            }
        }



        private void StartHandAnimation()
        {
            if (handAnimation != null)
                interactionSystem.StopCoroutine(handAnimation);

            handAnimation = interactionSystem.StartCoroutine(AnimateHand());
        }

        private IEnumerator AnimateHand()
        {
            float time = 0;
            imageTransform.anchoredPosition = start;

            while (time < pullDuration)
            {
                time += Time.deltaTime;

                imageTransform.anchoredPosition = Vector2.Lerp(start, end, pullCurve.Evaluate(time / pullDuration));

                yield return null;
            }

            imageTransform.anchoredPosition = end;
        }
    }
}
