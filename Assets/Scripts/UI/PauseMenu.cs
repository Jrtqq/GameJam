using BlueBeard.Player.InGameMenues;
using UnityEngine;

namespace BlueBeard.UI
{
    public class PauseMenu : MonoBehaviour
    {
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
        }
    }
}