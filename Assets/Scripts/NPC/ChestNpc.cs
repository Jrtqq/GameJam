using BlueBeard.DialogSystem;
using BlueBeard.Items;
using UnityEngine;

namespace BlueBeard.NPC
{
    public class ChestNpc : MonoBehaviour
    {
        private new Transform transform;

        private void Awake()
        {
            transform = base.transform;
        }

        private void OnTriggerEnter(Collider other)
        {
            Debug.Log(other.TryGetComponent(out LoreItem _));

            if (other.TryGetComponent(out LoreItem item))
            {
                TextVisuilizer.Instance.Send(item.NpcText, transform);

                if (item.GivesKey)
                {
                    Keys.Instance.Increment();
                }

                Destroy(item.gameObject);
            }
        }
    }
}