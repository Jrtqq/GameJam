using BlueBeard.Items;
using BlueBeard.Items.System;
using BlueBeard.Management;
using BlueBeard.Management.GameStates;
using BlueBeard.Player.ItemInteraction;
using System.Collections;
using UnityEngine;

public class ChestController : MonoBehaviour
{
    [SerializeField] private Door safeDoor;
    [SerializeField] private GameObject chest;
    [SerializeField] private InteractionSystem interactions;

    private void OnEnable()
    {
        GameFlowController.Instance.StateChanged += OnGameStateChanged;
    }

    private void OnDisable()
    {
        GameFlowController.Instance.StateChanged -= OnGameStateChanged;
    }

    private void OnGameStateChanged(IGameState state)
    {
        if (state is IdleState)
        {
            StartCoroutine(WaitPlayerTurnedAround());
        }
    }

    private IEnumerator WaitPlayerTurnedAround()
    {
        while (interactions.Pointed is Door == false)
        {
            yield return null;
        }

        chest.SetActive(true);
        Destroy(this);
    }
}
