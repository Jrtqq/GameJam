using BlueBeard.Player.ItemInteraction;
using UnityEngine;
using UnityEngine.UI;

namespace BlueBeard.UI
{
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] private Sprite defaultCellSprite;
        [SerializeField] private GameObject cellPrefab;
        [SerializeField] private InteractionSystem interactionSystem;

        private Image[] cells;

        private void Start()
        {
            cells = new Image[interactionSystem.Inventory.Length];

            for (int i = 0; i < interactionSystem.Inventory.Length; i++)
            {
                cells[i] = Instantiate(cellPrefab, transform).GetComponent<Image>();
            }
        }

        private void LateUpdate()
        {
            for (int i = 0; i < cells.Length; i++)
            {
                if (interactionSystem.Inventory.Selected == i)
                    cells[i].color = Color.red;
                else
                    cells[i].color = Color.white;

                if (interactionSystem.Inventory.Items[i] == null)
                    cells[i].sprite = defaultCellSprite;
                else
                {
                    cells[i].sprite = interactionSystem.Inventory.Items[i].GetInfo().Sprite;
                }
            }
        }
    }
}