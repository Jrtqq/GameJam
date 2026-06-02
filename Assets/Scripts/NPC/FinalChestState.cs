using BlueBeard.Items.System;
using System;
using UnityEngine;

public class FinalChestState : MonoBehaviour, IActivatable
{
    [SerializeField] private GameObject finalDoor;
    [SerializeField] private FinalDiary diary;
    [SerializeField] private Transform WifeVersesParent;

    public event Action<object> Triggered;

    public void Interact()
    {
        foreach (WifeVerse verse in WifeVersesParent.GetComponentsInChildren<WifeVerse>())
        {
            if (verse.CheckAnswer() == false)
            {
                OnAnswersIncorrect();
                return;
            }
        }

        OnAnswersCorrect();
    }

    private void OnAnswersCorrect()
    {
        finalDoor.SetActive(true);
        Debug.Log("w");
    }

    private void OnAnswersIncorrect()
    {
        Debug.Log("you LOOOOOOOOSE");
    }
}