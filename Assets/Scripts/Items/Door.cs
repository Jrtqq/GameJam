using BlueBeard.Items.System;
using BlueBeard.Management.Contexts;
using System;
using System.Collections;
using UnityEngine;

namespace BlueBeard.Items
{
    public class Door : MonoBehaviour, IActivatable
    {
        private const float OpenDuration = 1;

        [SerializeField] private AudioSource openSound;
        [SerializeField] private Transform left;
        [SerializeField] private Transform right;
        [field:SerializeField] public Transform DoorConnection { get; private set; }

        [SerializeField] private Collider interactionTrigger;

        [SerializeField] private float openAngle = 92;

        public bool Open { get; private set; } = false;

        public event Action<object> Triggered;

        private Coroutine leftCoroutine;
        private Coroutine rightCoroutine;

        private Quaternion leftStart;
        private Quaternion rightStart;

        private void Awake()
        {
            leftStart = left.rotation;
            rightStart = right.rotation;
        }

        public void Interact()
        {
            if (Open == false)
                OpenDoor();
            else
                Close();

            openSound.Play();
            Triggered?.Invoke(this);
        }

        public void CloseManully()
        {
            left.rotation = leftStart;
            right.rotation = rightStart;

            Open = false;
        }

        public void SetInteractionEnabled(bool value)
        {
            interactionTrigger.enabled = value;
        }

        private void OpenDoor()
        {
            if (leftCoroutine != null)
                StopCoroutine(leftCoroutine);
            if (rightCoroutine != null)
                StopCoroutine(rightCoroutine);

            float angle;

            if (Vector3.Dot(DoorConnection.forward, (PlayerContext.Instance.Position - DoorConnection.position).normalized) >= 0)
                angle = -openAngle;
            else
                angle = openAngle;

            Quaternion leftTarget = left.rotation * Quaternion.Euler(0, angle, 0);
            Quaternion rightTarget = right.rotation * Quaternion.Euler(0, -angle, 0);

            leftCoroutine = StartCoroutine(AnimateOpen(left, leftTarget));
            rightCoroutine = StartCoroutine(AnimateOpen(right, rightTarget));

            Open = true;
        }

        private void Close()
        {
            if (leftCoroutine != null)
                StopCoroutine(leftCoroutine);
            if (rightCoroutine != null)
                StopCoroutine(rightCoroutine);

            leftCoroutine = StartCoroutine(AnimateOpen(left, leftStart));
            rightCoroutine = StartCoroutine(AnimateOpen(right, rightStart));

            Open = false;
        }

        private IEnumerator AnimateOpen(Transform target, Quaternion targetRotation)
        {
            float t = 0;
            Quaternion startRotation = target.rotation;

            while (t < OpenDuration)
            {
                target.rotation = Quaternion.Lerp(target.rotation, targetRotation, 0.05f);
                t += Time.deltaTime;
                yield return null;
            }

            target.rotation = targetRotation;
        }
    }
}
