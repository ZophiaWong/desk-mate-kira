using System.Collections.Generic;
using UnityEngine;

namespace DeskMate
{
    public sealed class Live2DModelController : MonoBehaviour
    {
        private readonly Dictionary<string, float> parameters = new Dictionary<string, float>();

        private SpriteRenderer placeholderRenderer;
        private Transform visualRoot;
        private Color targetColor = new Color(0.95f, 0.86f, 1f, 1f);
        private Vector3 baseScale = Vector3.one;
        private float pulseUntil;

        public Transform VisualRoot => visualRoot;
        public string CurrentMotion { get; private set; } = "idle";
        public string CurrentExpression { get; private set; } = "neutral";

        private void Awake()
        {
            EnsurePlaceholder();
        }

        private void Update()
        {
            if (placeholderRenderer == null)
            {
                return;
            }

            placeholderRenderer.color = Color.Lerp(placeholderRenderer.color, targetColor, Time.deltaTime * 8f);

            float bob = Mathf.Sin(Time.time * 1.4f) * 0.02f;
            float pulse = Time.time < pulseUntil ? 1.06f : 1f;
            visualRoot.localScale = baseScale * pulse;
            visualRoot.localPosition = new Vector3(0f, bob, 0f);
        }

        public void PlayMotion(string motionId)
        {
            CurrentMotion = string.IsNullOrWhiteSpace(motionId) ? "idle" : motionId;
            if (CurrentMotion == "clicked" || CurrentMotion == "dragging")
            {
                pulseUntil = Time.time + 0.18f;
            }
        }

        public void SetExpression(string expressionId)
        {
            CurrentExpression = string.IsNullOrWhiteSpace(expressionId) ? "neutral" : expressionId;
            targetColor = ResolveExpressionColor(CurrentExpression);
        }

        public void SetParameter(string parameterId, float value)
        {
            if (!string.IsNullOrEmpty(parameterId))
            {
                parameters[parameterId] = value;
            }
        }

        public float GetParameter(string parameterId)
        {
            return !string.IsNullOrEmpty(parameterId) && parameters.TryGetValue(parameterId, out float value)
                ? value
                : 0f;
        }

        private void EnsurePlaceholder()
        {
            if (visualRoot != null)
            {
                return;
            }

            var visual = new GameObject("Generated Live2D Placeholder");
            visual.transform.SetParent(transform, false);
            visual.transform.localPosition = Vector3.zero;
            visualRoot = visual.transform;
            baseScale = new Vector3(2.1f, 2.8f, 1f);

            placeholderRenderer = visual.AddComponent<SpriteRenderer>();
            placeholderRenderer.sprite = CreatePlaceholderSprite();
            placeholderRenderer.color = targetColor;
            placeholderRenderer.sortingOrder = 10;

            var collider = visual.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(0.92f, 0.96f);
            collider.offset = new Vector2(0f, 0.02f);
        }

        private static Sprite CreatePlaceholderSprite()
        {
            const int width = 128;
            const int height = 192;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.name = "GeneratedDeskMatePlaceholder";

            var transparent = new Color(0f, 0f, 0f, 0f);
            var body = new Color(0.95f, 0.86f, 1f, 1f);
            var outline = new Color(0.28f, 0.21f, 0.38f, 1f);
            var face = new Color(0.22f, 0.17f, 0.28f, 1f);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float nx = (x - width * 0.5f) / (width * 0.45f);
                    float ny = (y - height * 0.46f) / (height * 0.45f);
                    float distance = (nx * nx) + (ny * ny);
                    Color pixel = transparent;

                    if (distance <= 1f)
                    {
                        pixel = body;
                    }

                    if (distance > 0.9f && distance <= 1.05f)
                    {
                        pixel = outline;
                    }

                    bool leftEye = Mathf.Abs(nx + 0.25f) < 0.045f && Mathf.Abs(ny - 0.15f) < 0.08f;
                    bool rightEye = Mathf.Abs(nx - 0.25f) < 0.045f && Mathf.Abs(ny - 0.15f) < 0.08f;
                    bool mouth = Mathf.Abs(ny + 0.18f) < 0.025f && Mathf.Abs(nx) < 0.2f;
                    if (leftEye || rightEye || mouth)
                    {
                        pixel = face;
                    }

                    texture.SetPixel(x, y, pixel);
                }
            }

            texture.Apply();
            texture.filterMode = FilterMode.Bilinear;
            return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 96f);
        }

        private static Color ResolveExpressionColor(string expressionId)
        {
            switch (expressionId)
            {
                case "hovered":
                    return new Color(0.88f, 0.95f, 1f, 1f);
                case "clicked":
                    return new Color(1f, 0.88f, 0.9f, 1f);
                case "focus":
                    return new Color(0.82f, 0.96f, 0.9f, 1f);
                case "complete":
                    return new Color(1f, 0.94f, 0.72f, 1f);
                default:
                    return new Color(0.95f, 0.86f, 1f, 1f);
            }
        }
    }
}
