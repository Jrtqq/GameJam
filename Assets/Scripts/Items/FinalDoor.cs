using BlueBeard.Items.System;
using BlueBeard.Management;
using BlueBeard.Management.GameStates;
using System;
using System.Collections;
using UnityEngine;

namespace BlueBeard.Items
{
    public class FinalDoor : MonoBehaviour, IActivatable
    {
        private const int OpenDuration = 3;

        [SerializeField] private Transform rotating;

        public event Action<object> Triggered;

        private Coroutine coroutine;

        public void Interact()
        {
            if (Keys.Instance.Count >= Keys.KeysToComplete)
            {
                coroutine = StartCoroutine(AnimateOpen(160));
            }

            Triggered?.Invoke(this);
        }

        private IEnumerator AnimateOpen(float angle)
        {
            float t = 0;
            float y = rotating.eulerAngles.y;

            while (t < OpenDuration)
            {
                y = Mathf.Lerp(y, angle, t / OpenDuration);
                rotating.eulerAngles = new(rotating.eulerAngles.x, y, rotating.eulerAngles.z);

                t += Time.deltaTime;
                yield return null;
            }

            rotating.eulerAngles = new(rotating.eulerAngles.x, angle, rotating.eulerAngles.z);
        }
    }
}
