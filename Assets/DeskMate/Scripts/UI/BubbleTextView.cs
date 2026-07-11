using UnityEngine;
using UnityEngine.UI;

namespace DeskMate
{
    public sealed class BubbleTextView : MonoBehaviour
    {
        [SerializeField] private Text label;
        [SerializeField] private RectTransform rectTransform;
        [SerializeField] private Transform followTarget;
        [SerializeField] private Camera followCamera;
        [SerializeField] private Vector2 screenOffset = new Vector2(0f, 120f);

        private void Awake()
        {
            CacheComponents();
        }

        private void LateUpdate()
        {
            UpdateFollowPosition();
        }

        public void SetFollowTarget(Transform target, Camera camera, Vector2 offset)
        {
            followTarget = target;
            followCamera = camera;
            screenOffset = offset;
            CacheComponents();

            if (rectTransform != null)
            {
                rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            }

            UpdateFollowPosition();
        }

        public void SetText(string text)
        {
            CacheComponents();
            if (label == null)
            {
                return;
            }

            label.text = text ?? string.Empty;
            gameObject.SetActive(!string.IsNullOrEmpty(label.text));
            UpdateFollowPosition();
        }

        private void UpdateFollowPosition()
        {
            if (followTarget == null || rectTransform == null)
            {
                return;
            }

            Camera camera = followCamera != null ? followCamera : Camera.main;
            if (camera == null)
            {
                return;
            }

            Vector2 screenPosition = (Vector2)camera.WorldToScreenPoint(followTarget.position) + screenOffset;
            RectTransform parentRect = rectTransform.parent as RectTransform;
            if (parentRect != null &&
                RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPosition, null, out Vector2 localPosition))
            {
                rectTransform.anchoredPosition = localPosition;
                return;
            }

            rectTransform.position = screenPosition;
        }

        private void CacheComponents()
        {
            if (label == null)
            {
                label = GetComponent<Text>();
            }

            if (rectTransform == null)
            {
                rectTransform = GetComponent<RectTransform>();
            }
        }
    }
}
