using BlueBeard.Player.ItemInteraction;
using UnityEngine;

namespace BlueBeard.UI
{
    public class InteractionUI : MonoBehaviour
    {
        [Header("Player dependency")]
        [SerializeField] private new Transform camera;
        [SerializeField] private InteractionSystem interactor;

        [Header("Settings")]
        [SerializeField] private InteractionUIAnimation animator;
        [SerializeField] private GameObject promptPrefab;
        [SerializeField] private Vector3 promptOffset = new(0, 1, 0.5f);

        private Transform instantiated = null;

        private void LateUpdate()
        {
            if (interactor == null)
                return;

            if (interactor.Pointed != null)
            {
                if (instantiated != null)
                    LookOnPlayer();
                else
                    Spawn();
            }
            else
            {
                if (instantiated != null)
                    Despawn();
            }
        }

        private void LookOnPlayer()
        {
            Vector3 toCamera = camera.position - instantiated.position;
            instantiated.rotation = Quaternion.LookRotation(-toCamera.normalized, Vector3.up);
        }

        private void Spawn()
        {
            Vector3 toCamera = camera.position - transform.position;
            Vector3 position = interactor.PointedTransform.position
                + (interactor.transform.position - interactor.PointedTransform.position).normalized * promptOffset.z
                + new Vector3(promptOffset.x, promptOffset.y, 0);

            instantiated = Instantiate(
                promptPrefab,
                position, 
                Quaternion.LookRotation(-toCamera.normalized, Vector3.up)).transform;
            instantiated.SetParent(transform);

            CanvasGroup canvasGroup = instantiated.GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0;

            animator.Create(canvasGroup);
        }

        private void Despawn()
        {
            GameObject toDespawn = instantiated.gameObject;

            animator.Remove(instantiated.GetComponent<CanvasGroup>(), () => Destroy(toDespawn));
            instantiated = null;
        }
    }
}
