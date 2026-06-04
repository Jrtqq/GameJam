using BlueBeard.Items.System;
using BlueBeard.Management.Contexts;
using BlueBeard.Player.Input;
using UnityEngine;

namespace BlueBeard.Player.ItemInteraction
{
    public class InteractionSystem : MonoBehaviour
    {
        /// <summary>
        /// There are 3 types of interaction:
        ///     Active - let the interacted item fully deside what to do
        ///     Drag - simply drag an item
        ///     Inventory - keep item in the Inventory
        /// </summary>

        [SerializeField] private Activator activator;
        [SerializeField] private Dragger dragger;
        [SerializeField] private Inventory inventory;

        [Header("Dependencies and settings")]
        [SerializeField] private new Camera camera;
        [SerializeField] private LayerMask raycastMask;
        [SerializeField] private float raycastDistance;
        [SerializeField] private PlayerContext playerContext;

        public IInteractable Pointed { get; private set; }
        public IStorable Storagable { get; private set; }
        public Transform PointedTransform { get; private set; }
        public PlayerContext PlayerContext => playerContext;

        public Activator Activator => activator;
        public Dragger Dragger => dragger;
        public Inventory Inventory => inventory;

        private void Awake()
        {
            activator.Init(this);
            dragger.Init(this);
            inventory.Init(this);
        }

        private void OnEnable()
        {
            activator.OnEnable();
            dragger.OnEnable();
            inventory.OnEnable();
        }

        private void OnDisable()
        {
            activator.OnDisable();
            dragger.OnDisable();
            inventory.OnDisable();
        }

        private void Update()
        {
            if (Physics.Raycast(
                camera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f)),
                out RaycastHit hit,
                raycastDistance,
                raycastMask,
                QueryTriggerInteraction.Collide))
            {
                if (hit.transform.TryGetComponent(out IInteractable item))
                {
                    Pointed = item;
                    PointedTransform = hit.transform;
                }
                if (hit.transform.TryGetComponent(out IStorable storagable))
                {
                    Storagable = storagable;
                }
            }
            else
            {
                Pointed = null;
                PointedTransform = hit.transform;
            }
        }

        private void FixedUpdate()
        {
            dragger.FixedUpdate();
        }
    }
}
