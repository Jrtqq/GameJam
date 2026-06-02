using TMPro;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace BlueBeard.UI
{
    public class DialogAnimator : MonoBehaviour
    {
        private const float AddLetterCooldown = 0.05f;
        private const float IdleTime = 4;

        [SerializeField] private Vector3 posOffset = new(0, 3, 0);
        [SerializeField] private TMP_Text text;
        [SerializeField] private RectTransform rectTransform;

        private Transform linkedTransform;
        private RectTransform canvas;
        private new Camera camera;
        private string currentTarget;

        private float nextResetTime;
        private float nextAddLetterTime;

        public void Init(Transform linked, RectTransform canvas, Camera camera)
        {
            linkedTransform = linked;
            this.canvas = canvas;
            this.camera = camera;
        }

        private void LateUpdate()
        {
            if (currentTarget == null || currentTarget.Length <= 0)
                return;

            if (Time.time > nextResetTime)
            {
                //Debug.Log($"<color=green>{Transform} is resseting</color>");

                ResetSelf();
                return;
            }

            //Debug.Log($"<color=green>{Transform} performs update</color>");

            MoveTextPosition();

            if (text.text == currentTarget)
            {

            }
            else
            {

                if (Time.time > nextAddLetterTime)
                {
                    AddLetter();

                    nextAddLetterTime = Time.time + AddLetterCooldown;
                }

                nextResetTime = Time.time + IdleTime;
            }
        }

        public void StartTexting(string target)
        {
            //Debug.Log($"<color=green>{Transform} got textComponent: {target}</color>");

            text.text = "";
            currentTarget = target;

            nextAddLetterTime = 0;
            nextResetTime += Time.time + IdleTime;
        }

        private void ResetSelf()
        {
            currentTarget = null;
            text.text = "";
        }

        private void AddLetter()
        {
            if (text.text.Length >= currentTarget.Length)
                return;

            text.text += currentTarget[text.text.Length];
        }

        private void MoveTextPosition()
        {
            Vector3 worldTarget = (linkedTransform != null ? linkedTransform.position : rectTransform.position);

            Vector3 vp = camera.WorldToViewportPoint(worldTarget + posOffset);
            bool isBehind = vp.z < 0f;

            if (isBehind)
            {
                // WorldToViewportPoint зеркалит x/y при z < 0 — исправляем
                vp.x = 1f - vp.x;
                vp.y = 1f - vp.y;
            }

            float cw = canvas.rect.width;
            float ch = canvas.rect.height;

            float limitX = cw * 0.5f - rectTransform.rect.width * 0.5f;
            float limitY = ch * 0.5f - rectTransform.rect.height * 0.5f;

            float rawX = (vp.x - 0.5f) * cw;
            float rawY = (vp.y - 0.5f) * ch;

            rectTransform.anchoredPosition = Vector2.Lerp(
                rectTransform.anchoredPosition,
                isBehind ? ProjectToEdge(rawX, rawY, limitX, limitY) : new Vector2(Mathf.Clamp(rawX, -limitX, limitX), Mathf.Clamp(rawY, -limitY, limitY)),
                0.1f);
        }

        private static Vector2 ProjectToEdge(float x, float y, float limitX, float limitY)
        {
            // Крайний вырожденный случай: смотрим точно в противоположную сторону
            if (x == 0f && y == 0f) return new Vector2(0f, -limitY);

            float sx = Mathf.Abs(x) > 1e-4f ? limitX / Mathf.Abs(x) : float.MaxValue;
            float sy = Mathf.Abs(y) > 1e-4f ? limitY / Mathf.Abs(y) : float.MaxValue;

            float s = Mathf.Min(sx, sy); // наименьший масштаб = первое касание края
            return new Vector2(x * s, y * s);
        }
    }
}