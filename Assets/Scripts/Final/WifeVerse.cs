using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class WifeVerse : MonoBehaviour
{
    private readonly Vector2 disconnectOffset = new(-70, 35);

    [SerializeField] private GuiltVerse correct;
    [SerializeField] private new RectTransform transform;

    private GuiltVerse connected;
    private RectTransform connectedTransform;

    public bool CheckAnswer()
    {
        return connected == correct;
    }

    public void Connect(GuiltVerse verse, RectTransform verseTransform)
    {
        if (connected != null)
        {
            connectedTransform.anchoredPosition = transform.anchoredPosition + disconnectOffset;
            connected.Disconnect();
            Debug.Log($"{connected.name} disconnecting, {verse.name} connecting");
        }

        connected = verse;
        connectedTransform = verseTransform;

        verseTransform.anchoredPosition = transform.anchoredPosition;
    }

    public void Disconnect()
    {
        connected = null;
        connectedTransform = null;
    }
}