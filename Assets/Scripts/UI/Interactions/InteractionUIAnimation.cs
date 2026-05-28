using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace BlueBeard.UI
{
    [Serializable]
    public class InteractionUIAnimation
    {
        [SerializeField] private MonoBehaviour caller;
        [SerializeField] private AnimationCurve curve;
        [SerializeField] private float duration;

        private Coroutine process = null;

        public void Create(CanvasGroup obj, Action onComplete = null)
        {
            if (process != null)
            {
                caller.StopCoroutine(process);
                process = null;
            }

            caller.StartCoroutine(Animate(obj, obj.transform, 1, onComplete));
        }

        public void Remove(CanvasGroup obj, Action onComplete = null)
        {
            if (process != null)
            {
                caller.StopCoroutine(process);
                process = null;
            }

            caller.StartCoroutine(Animate(obj, obj.transform, 0, onComplete));
        }

        public IEnumerator Animate(CanvasGroup obj, Transform transform, float targetAlpha, Action onComplete = null)
        {
            float startAlpha = obj.alpha;
            float evaluated = 0f;
            float curveT;

            float totalDuration = duration * math.abs(targetAlpha - obj.alpha);

            while (evaluated < totalDuration)
            {
                if (obj == null)
                    break;

                evaluated += Time.deltaTime;
                curveT = curve.Evaluate(evaluated / totalDuration);

                obj.alpha = Mathf.Lerp(startAlpha, targetAlpha, curveT);

                yield return null;
            }

            if (obj != null)
            {
                obj.alpha = targetAlpha;
                onComplete?.Invoke();
            }
        }
    }
}
