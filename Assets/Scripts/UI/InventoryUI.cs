using BlueBeard.Items.System;
using BlueBeard.Player.ItemInteraction;
using UnityEngine;
using UnityEngine.UI;

namespace BlueBeard.UI
{
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] private Image hand;
        [SerializeField] private Sprite defaultCellSprite;
        [SerializeField] private GameObject cellPrefab;
        [SerializeField] private InteractionSystem interactionSystem;

        private Image[] cells;
        private int currentSelected = -1;

        private void OnEnable()
        {
            interactionSystem.Inventory.CellChanged += UpdateCell;
            interactionSystem.Inventory.SelectedChanged += UpdateSelected;
        }

        private void OnDisable()
        {
            interactionSystem.Inventory.CellChanged -= UpdateCell;
            interactionSystem.Inventory.SelectedChanged -= UpdateSelected;
        }

        private void Start()
        {
            cells = new Image[interactionSystem.Inventory.Length];

            for (int i = 0; i < interactionSystem.Inventory.Length; i++)
            {
                cells[i] = Instantiate(cellPrefab, transform).GetComponent<Image>();
            }
        }

        private void UpdateCell(int index, Sprite sprite)
        {
            cells[index].sprite = sprite != null ? sprite : defaultCellSprite;

            if (currentSelected == index)
            {
                hand.sprite = sprite != null ? sprite : null;
            }
        }

        private void UpdateSelected(int index)
        {
            if (currentSelected >= 0 && currentSelected < cells.Length)
                cells[currentSelected].color = Color.white;

            if (index >= 0 && index < cells.Length)
            {
                cells[index].color = new(0.1647058f, 0.5568628f, 0.7607843f, 1);

                if (cells[index].sprite == defaultCellSprite)
                    hand.sprite = null;
                else
                    hand.sprite = cells[index].sprite;
            }
            else
            {
                hand.sprite = null;
            }

            currentSelected = index;
        }
    }
}