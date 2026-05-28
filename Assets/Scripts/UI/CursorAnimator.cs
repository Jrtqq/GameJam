using UnityEngine;
using UnityEngine.UI;
using BlueBeard.Player.ItemInteraction;

namespace BlueBeard.UI
{
    public class CursorAnimator : MonoBehaviour
    {
        [SerializeField] private InteractionSystem interactor;
        [SerializeField] private Image imageComponent;
        [SerializeField] private Sprite defaultCursor;
        [SerializeField] private Sprite pointedOnItem;

        private void Update()
        {
            if (interactor.Pointed == null)
                imageComponent.sprite = defaultCursor;
            else
                imageComponent.sprite = pointedOnItem;

        }
    }
}
