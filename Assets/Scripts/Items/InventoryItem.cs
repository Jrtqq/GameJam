using BlueBeard.Items.System;
using BlueBeard.Management.Contexts;
using BlueBeard.Player.ItemInteraction;
using System;
using UnityEngine;

namespace BlueBeard.Items
{
    public class InventoryItem : MonoBehaviour, IStorable
    {
        [SerializeField] private float throwForce = 100;
        [SerializeField] private float throwOffsetRatio = 0.3f;

        [SerializeField] private Sprite sprite;
        [SerializeField] private new string name;
        [SerializeField] private string description;

        private new Transform transform;
        private new Rigidbody rigidbody;

        public event Action<object> Triggered;

        private void Awake()
        {
            transform = base.transform;
            rigidbody = GetComponent<Rigidbody>();
        }

        public IStorable Take()
        {
            Triggered?.Invoke(true);

            gameObject.SetActive(false);
            return this;
        }

        public void Throw()
        {
            Triggered?.Invoke(false);

            Transform camera = PlayerContext.Instance.CameraTransform;
            transform.SetPositionAndRotation(
                camera.position + camera.forward * throwOffsetRatio,
                camera.rotation);
            gameObject.SetActive(true);

            rigidbody.linearVelocity = (transform.forward * throwForce) / rigidbody.mass;
        }

        public void Use()
        {
            Debug.Log("Using item!!!");
        }

        public InventoryItemInfo GetInfo() => new() { Sprite = sprite, Name = name, Description = description };
    }
}
