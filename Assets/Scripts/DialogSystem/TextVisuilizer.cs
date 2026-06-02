using BlueBeard.UI;
using System.Collections.Generic;
using UnityEngine;

namespace BlueBeard.DialogSystem
{
    public class TextVisuilizer : MonoBehaviour
    {
        public static TextVisuilizer Instance;

        [SerializeField] private RectTransform textCanvas;
        [SerializeField] private DialogAnimator animatorPrefab;

        private Dictionary<Transform, DialogAnimator> pool = new();

        public void Send(string text, Transform transform)
        {
            //Debug.Log($"<color=red>{Transform.name} SENT: {textComponent}</color>");

            if (text == null || text.Length <= 0)
                return;

            if (pool.TryGetValue(transform, out DialogAnimator animator))
            {
                //Debug.Log($"<color=red>dictionary already exists for {Transform.name}</color>");
                animator.StartTexting(text);
            }
            else
            {
                //Debug.Log($"<color=red>creating dictionary for {Transform.name}</color>");
                DialogAnimator instantiated = Instantiate(animatorPrefab, textCanvas, false);

                instantiated.Init(transform, textCanvas, Camera.main);
                pool.Add(transform, instantiated);

                instantiated.StartTexting(text);
            }
        }

        public void Init()
        {
            if (Instance != null)
            {
                Destroy(Instance);
                Debug.LogWarning("Singleton instance destroyed");
            }

            Instance = this;
        }
    }
}