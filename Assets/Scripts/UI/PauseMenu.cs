using BlueBeard.Management.Contexts;
using BlueBeard.Player.InGameMenues;
using UnityEngine;
using UnityEngine.UI;

namespace BlueBeard.UI
{
    public class PauseMenu : MonoBehaviour
    {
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

            compassion.fillAmount = PlayerContext.Instance.ScaleController.Compassion.Value;
            determination.fillAmount = PlayerContext.Instance.ScaleController.Determination.Value;
        }
    }
}