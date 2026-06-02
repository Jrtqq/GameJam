using BlueBeard.Items.System;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class GuiltVerse : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [SerializeField] private Canvas canvas;

    private new RectTransform transform;
    private TMP_Text textComponent;

    private WifeVerse connected;

    public string Text => textComponent.text;

    private void Awake()
    {
        transform = GetComponent<RectTransform>();
        textComponent = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (connected != null)
        {
            connected.Disconnect();
            connected = null;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        WifeVerse target = FindContainerUnder(eventData);

        if (target != null)
        {
            target.Connect(this, transform);
            connected = target;
        }
    }

    private WifeVerse FindContainerUnder(PointerEventData eventData)
    {
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var hit in results)
        {
            if (hit.gameObject.TryGetComponent(out WifeVerse wifeVerse))
                return wifeVerse;
        }

        return null;
    }

    public void Disconnect()
    {
        connected = null;
    }
}