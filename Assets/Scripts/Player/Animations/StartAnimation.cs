using BlueBeard.Player.ItemInteraction;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class StartAnimation : MonoBehaviour
{
    [SerializeField] private InteractionSystem interactions;
    [SerializeField] private Image imageComponent;
    [SerializeField] private RectTransform imageTransform;
    [SerializeField] private Sprite keys;

    [SerializeField] private float keysGrabTime;
    [SerializeField] private float pullDuration;
    [SerializeField] private AnimationCurve curve;
    [SerializeField] private Vector2 startPosition;
    [SerializeField] private Vector2 endPosition;

    private void Start()
    {
        interactions.enabled = false;
        imageComponent.sprite = null;
        imageTransform.anchoredPosition = endPosition;

        StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        yield return new WaitForSeconds(keysGrabTime);

        imageComponent.sprite = keys;
        imageComponent.color = new(imageComponent.color.r, imageComponent.color.g, imageComponent.color.b, 1);
        imageTransform.anchoredPosition = startPosition;

        float time = 0;

        while (time < pullDuration)
        {
            time += Time.deltaTime;
            imageTransform.anchoredPosition = Vector2.Lerp(startPosition, endPosition, curve.Evaluate(time / pullDuration));

            yield return null;
        }

        time = 0;

        while (time < pullDuration)
        {
            time += Time.deltaTime;
            imageTransform.anchoredPosition = Vector2.Lerp(endPosition, startPosition, curve.Evaluate(time / pullDuration));

            yield return null;
        }

        imageTransform.anchoredPosition = startPosition;
        imageComponent.color = new(imageComponent.color.r, imageComponent.color.g, imageComponent.color.b, 0);
        Destroy(this);
        interactions.enabled = true;
    }
}
