using BlueBeard.Management;
using BlueBeard.Management.GameStates;
using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
    [SerializeField] private TMP_Text ui;

    private bool active = false;

    private void OnEnable()
    {
        GameFlowController.Instance.StateChanged += OnStateChanged;
    }

    private void Update()
    {
        if (active)
        {
            float remaining = 120 - ExploreTimer.Instance.Evaluated;
            ui.text = $"{Mathf.FloorToInt(remaining / 60)}:{Mathf.FloorToInt(remaining % 60):00}";
        }
    }

    private void OnStateChanged(IGameState state)
    {
        if (state is ExplorationState)
        {
            ShowTimer();
        }
        else if (state is HidingState)
        {
            HideTimer();
        }
    }

    private void ShowTimer()
    {
        active = true;
        ui.text = "0:00";
        ui.enabled = true;
    }

    private void HideTimer()
    {
        active = false;
        ui.enabled = false;
    }
}
