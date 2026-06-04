using BlueBeard.Management.Contexts;
using BlueBeard.Player.InGameMenues;
using UnityEngine;
using UnityEngine.UI;

namespace BlueBeard.UI
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private Sprite comp0;
        [SerializeField] private Sprite comp1;
        [SerializeField] private Sprite comp2;
        [SerializeField] private Sprite comp3;
        [SerializeField] private Sprite comp4;
        [SerializeField] private Sprite det0;
        [SerializeField] private Sprite det1;
        [SerializeField] private Sprite det2;
        [SerializeField] private Sprite det3;
        [SerializeField] private Sprite det4;

        [SerializeField] private Image compassion;
        [SerializeField] private Image determination;
        [SerializeField] private InGameMenues menuesController;

        private void OnEnable()
        {
            menuesController.Paused += OnPause;
        }

        private void OnDisable()
        {
            menuesController.Paused -= OnPause;
        }

        private void OnPause(bool value)
        {
            transform.GetChild(0).gameObject.SetActive(value);

            float comp = PlayerContext.Instance.ScaleController.Compassion.Value;
            float det = PlayerContext.Instance.ScaleController.Determination.Value;

            if (comp < 0.2f)
            {
                compassion.sprite = comp0;
            }
            else if (comp < 0.4f)
            {
                compassion.sprite = comp1;
            }
            else if (comp < 0.6f)
            {
                compassion.sprite = comp2;
            }
            else if (comp < 0.8f)
            {
                compassion.sprite = comp3;
            }
            else
            {
                compassion.sprite = comp4;
            }

            if (det < 0.2f)
            {
                determination.sprite = det0;
            }
            else if (det < 0.4f)
            {
                determination.sprite = det1;
            }
            else if (det < 0.6f)
            {
                determination.sprite = det2;
            }
            else if (det < 0.8f)
            {
                determination.sprite = det3;
            }
            else
            {
                determination.sprite = det4;
            }
        }
    }
}