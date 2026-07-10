using System.Collections.Generic;
using UnityEngine;

namespace DeskMate
{
    public sealed class Live2DModelController : MonoBehaviour
    {
        private readonly Dictionary<string, float> parameters = new Dictionary<string, float>();
        private readonly HashSet<string> warningKeys = new HashSet<string>();

        [SerializeField] private Transform modelRoot;
        [SerializeField] private Animator animator;
        [SerializeField] private Animation legacyAnimation;
        [SerializeField] private Live2DAssetRegistry assetRegistry;

        private SpriteRenderer placeholderRenderer;
        private Transform visualRoot;
        private Color targetColor = new Color(0.95f, 0.86f, 1f, 1f);
        private Vector3 baseScale = Vector3.one;
        private float pulseUntil;

        public Transform VisualRoot
        {
            get
            {
                if (modelRoot != null)
                {
                    return modelRoot;
                }

                EnsurePlaceholder();
                return visualRoot;
            }
        }

        public string CurrentMotion { get; private set; } = "idle";
        public string CurrentExpression { get; private set; } = "neutral";
        public bool IsReady => VisualRoot != null;

        private void Awake()
        {
            if (modelRoot == null)
            {
                EnsurePlaceholder();
            }

            ResolvePlaybackComponents();
        }

        private void Update()
        {
            if (placeholderRenderer == null || visualRoot == null)
            {
                return;
            }

            placeholderRenderer.color = Color.Lerp(placeholderRenderer.color, targetColor, Time.deltaTime * 8f);

            float bob = Mathf.Sin(Time.time * 1.4f) * 0.02f;
            float pulse = Time.time < pulseUntil ? 1.06f : 1f;
            visualRoot.localScale = baseScale * pulse;
            visualRoot.localPosition = new Vector3(0f, bob, 0f);
        }

        public void Configure(
            Live2DAssetRegistry registry,
            Transform newModelRoot = null,
            Animator newAnimator = null,
            Animation newLegacyAnimation = null)
        {
            assetRegistry = registry;
            if (newModelRoot != null)
            {
                modelRoot = newModelRoot;
                RemovePlaceholder();
            }

            if (newAnimator != null)
            {
                animator = newAnimator;
            }

            if (newLegacyAnimation != null)
            {
                legacyAnimation = newLegacyAnimation;
            }

            ResolvePlaybackComponents();
        }

        public void PlayMotion(string motionId)
        {
            string requestedMotion = NormalizeKey(motionId, "idle");
            string resolvedMotion = ResolveMotionKey(requestedMotion);
            CurrentMotion = resolvedMotion;

            AnimationClip clip = assetRegistry != null ? assetRegistry.GetMotion(resolvedMotion) : null;
            if (clip != null)
            {
                PlayClip(resolvedMotion, clip);
            }

            if (resolvedMotion == "click" || resolvedMotion == "clicked" || resolvedMotion == "drag" || resolvedMotion == "dragging")
            {
                pulseUntil = Time.time + 0.18f;
            }
        }

        public void SetExpression(string expressionId)
        {
            string requestedExpression = NormalizeKey(expressionId, "neutral");
            string resolvedExpression = ResolveExpressionKey(requestedExpression);
            CurrentExpression = resolvedExpression;
            targetColor = ResolveExpressionColor(CurrentExpression);
        }

        public void PlayExpression(string expressionKey)
        {
            SetExpression(expressionKey);
        }

        public void SetVisible(bool visible)
        {
            Transform root = VisualRoot;
            if (root != null)
            {
                root.gameObject.SetActive(visible);
            }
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

        private string ResolveMotionKey(string requestedMotion)
        {
            if (assetRegistry == null)
            {
                return requestedMotion;
            }

            string resolvedMotion = assetRegistry.ResolveMotionKey(requestedMotion);
            if (resolvedMotion != requestedMotion)
            {
                WarnOnce(
                    $"missing-motion:{requestedMotion}",
                    $"[Live2DModelController] Missing motion: {requestedMotion}. Falling back to {resolvedMotion}.");
            }

            return resolvedMotion;
        }

        private string ResolveExpressionKey(string requestedExpression)
        {
            if (assetRegistry == null)
            {
                return requestedExpression;
            }

            string resolvedExpression = assetRegistry.ResolveExpressionKey(requestedExpression);
            if (resolvedExpression != requestedExpression)
            {
                WarnOnce(
                    $"missing-expression:{requestedExpression}",
                    $"[Live2DModelController] Missing expression: {requestedExpression}. Falling back to {resolvedExpression}.");
            }

            return resolvedExpression;
        }

        private void PlayClip(string motionKey, AnimationClip clip)
        {
            ResolvePlaybackComponents();
            if (legacyAnimation != null)
            {
                if (legacyAnimation.GetClip(motionKey) == null)
                {
                    legacyAnimation.AddClip(clip, motionKey);
                }

                legacyAnimation.clip = clip;
                legacyAnimation.Play(motionKey);
                return;
            }

            if (animator != null)
            {
                if (animator.runtimeAnimatorController != null)
                {
                    animator.Play(motionKey, 0, 0f);
                    return;
                }

                WarnOnce(
                    $"animator-no-controller:{motionKey}",
                    $"[Live2DModelController] Animator has no controller for motion: {motionKey}.");
            }
        }

        private void ResolvePlaybackComponents()
        {
            Transform searchRoot = modelRoot != null ? modelRoot : transform;
            if (animator == null)
            {
                animator = searchRoot.GetComponentInChildren<Animator>(true);
            }

            if (legacyAnimation == null)
            {
                legacyAnimation = searchRoot.GetComponentInChildren<Animation>(true);
            }
        }

        private void WarnOnce(string key, string message)
        {
            if (warningKeys.Add(key))
            {
                Debug.LogWarning(message, this);
            }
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

        private void RemovePlaceholder()
        {
            if (placeholderRenderer == null)
            {
                if (visualRoot != null && visualRoot != modelRoot)
                {
                    visualRoot = null;
                }

                return;
            }

            GameObject placeholder = placeholderRenderer.gameObject;
            placeholderRenderer = null;
            if (visualRoot == placeholder.transform)
            {
                visualRoot = null;
            }

            placeholder.SetActive(false);
            if (Application.isPlaying)
            {
                Destroy(placeholder);
            }
            else
            {
                DestroyImmediate(placeholder);
            }
        }

        private static string NormalizeKey(string key, string fallback)
        {
            return string.IsNullOrWhiteSpace(key) ? fallback : key.Trim().ToLowerInvariant();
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
                case "happy":
                    return new Color(0.88f, 0.95f, 1f, 1f);
                case "clicked":
                case "surprised":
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
