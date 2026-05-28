using BlueBeard.Items.System;
using BlueBeard.Player.ItemInteraction;
using UnityEngine;

namespace BlueBeard.Items
{
    public class InventoryItem : MonoBehaviour, IStorable
    {
        [SerializeField] private Sprite sprite;
        [SerializeField] private new string name;
        [SerializeField] private string description;

        private new Transform transform;

        private void Awake()
        {
            transform = base.transform;
        }

        public IStorable Take(InteractionContext ctx)
        {
            gameObject.SetActive(false);
            return this;
        }

        public void Throw(InteractionContext ctx)
        {
            transform.position = ctx.Player.Position;
            gameObject.SetActive(true);
        }

        public void Use(InteractionContext ctx)
        {
            Debug.Log("Using item!!!");
        }

        public InventoryItemInfo GetInfo() => new() { Sprite = sprite, Name = name, Description = description };
    }
}
