using UnityEngine;

namespace DeskMate
{
    public sealed class CharacterHitArea : MonoBehaviour
    {
        private const string InteractionHitboxName = "Interaction Hitbox";

        [SerializeField] private Camera interactionCamera;
        [SerializeField] private Vector2 fallbackSize = new Vector2(2.2f, 3.4f);
        [SerializeField] private Vector2 fallbackOffset = new Vector2(0f, 1.35f);

        private Collider2D hitCollider;
        private RectTransform rectTransform;

        private void Awake()
        {
            CacheComponents();
        }

        public void Initialize(Camera camera)
        {
            interactionCamera = camera;
            CacheComponents();
        }

        public void ConfigureFallbackBounds(Vector2 size, Vector2 offset)
        {
            fallbackSize = new Vector2(Mathf.Max(0.01f, size.x), Mathf.Max(0.01f, size.y));
            fallbackOffset = offset;
        }

        public bool IsPointerInside(Vector2 screenPosition)
        {
            CacheComponents();

            if (hitCollider != null)
            {
                Camera camera = ResolveCamera();
                if (camera == null)
                {
                    return false;
                }

                Vector2 worldPosition = ScreenToWorldPoint(camera, screenPosition, transform.position.z);
                return hitCollider.OverlapPoint(worldPosition);
            }

            if (rectTransform != null)
            {
                return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, screenPosition, interactionCamera);
            }

            return IsInsideFallbackBounds(screenPosition);
        }

        public static CharacterHitArea AttachToVisualRoot(Transform visualRoot, Camera camera)
        {
            if (visualRoot == null)
            {
                return null;
            }

            GameObject interactionObject = ResolveInteractionObject(visualRoot);
            var hitArea = interactionObject.GetComponent<CharacterHitArea>();
            if (hitArea == null)
            {
                hitArea = interactionObject.AddComponent<CharacterHitArea>();
            }

            hitArea.Initialize(camera);
            hitArea.ConfigureColliderFromVisualRoot(visualRoot);
            return hitArea;
        }

        private static GameObject ResolveInteractionObject(Transform visualRoot)
        {
            if (visualRoot.GetComponent<Collider2D>() != null)
            {
                return visualRoot.gameObject;
            }

            Transform existingHitbox = visualRoot.Find(InteractionHitboxName);
            if (existingHitbox != null)
            {
                return existingHitbox.gameObject;
            }

            var hitbox = new GameObject(InteractionHitboxName);
            hitbox.transform.SetParent(visualRoot, false);
            return hitbox;
        }

        private void ConfigureColliderFromVisualRoot(Transform visualRoot)
        {
            var boxCollider = GetComponent<BoxCollider2D>();
            if (boxCollider == null)
            {
                boxCollider = gameObject.AddComponent<BoxCollider2D>();
            }

            if (transform == visualRoot && TryCalculateLocalRendererBounds(visualRoot, out Bounds ownBounds))
            {
                ApplyBoundsToCollider(boxCollider, ownBounds);
                ConfigureFallbackBounds(new Vector2(ownBounds.size.x, ownBounds.size.y), new Vector2(ownBounds.center.x, ownBounds.center.y));
                CacheComponents();
                return;
            }

            if (TryCalculateLocalRendererBounds(visualRoot, out Bounds bounds))
            {
                ApplyBoundsToCollider(boxCollider, bounds);
                ConfigureFallbackBounds(new Vector2(bounds.size.x, bounds.size.y), new Vector2(bounds.center.x, bounds.center.y));
                CacheComponents();
                return;
            }

            boxCollider.offset = fallbackOffset;
            boxCollider.size = fallbackSize;
            CacheComponents();
        }

        private static void ApplyBoundsToCollider(BoxCollider2D collider, Bounds bounds)
        {
            collider.offset = new Vector2(bounds.center.x, bounds.center.y);
            collider.size = new Vector2(
                Mathf.Max(bounds.size.x, 0.8f),
                Mathf.Max(bounds.size.y, 1.2f));
        }

        private bool IsInsideFallbackBounds(Vector2 screenPosition)
        {
            Camera camera = ResolveCamera();
            if (camera == null)
            {
                return false;
            }

            Vector3 worldPosition = ScreenToWorldPoint(camera, screenPosition, transform.position.z);
            Vector3 localPosition = transform.InverseTransformPoint(worldPosition);
            Vector2 min = fallbackOffset - (fallbackSize * 0.5f);
            Vector2 max = fallbackOffset + (fallbackSize * 0.5f);
            return localPosition.x >= min.x &&
                   localPosition.x <= max.x &&
                   localPosition.y >= min.y &&
                   localPosition.y <= max.y;
        }

        private Camera ResolveCamera()
        {
            return interactionCamera != null ? interactionCamera : Camera.main;
        }

        private void CacheComponents()
        {
            if (hitCollider == null)
            {
                hitCollider = GetComponent<Collider2D>();
            }

            if (rectTransform == null)
            {
                rectTransform = GetComponent<RectTransform>();
            }
        }

        private static Vector3 ScreenToWorldPoint(Camera camera, Vector2 screenPosition, float worldZ)
        {
            float depth = worldZ - camera.transform.position.z;
            return camera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, depth));
        }

        private static bool TryCalculateLocalRendererBounds(Transform root, out Bounds localBounds)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            localBounds = new Bounds(Vector3.zero, Vector3.zero);
            bool hasBounds = false;

            foreach (Renderer renderer in renderers)
            {
                if (renderer == null || renderer.bounds.size == Vector3.zero)
                {
                    continue;
                }

                EncapsulateWorldBounds(root, renderer.bounds, ref localBounds, ref hasBounds);
            }

            return hasBounds;
        }

        private static void EncapsulateWorldBounds(Transform root, Bounds worldBounds, ref Bounds localBounds, ref bool hasBounds)
        {
            Vector3 min = worldBounds.min;
            Vector3 max = worldBounds.max;
            Vector3[] corners =
            {
                new Vector3(min.x, min.y, min.z),
                new Vector3(min.x, min.y, max.z),
                new Vector3(min.x, max.y, min.z),
                new Vector3(min.x, max.y, max.z),
                new Vector3(max.x, min.y, min.z),
                new Vector3(max.x, min.y, max.z),
                new Vector3(max.x, max.y, min.z),
                new Vector3(max.x, max.y, max.z)
            };

            foreach (Vector3 corner in corners)
            {
                Vector3 localCorner = root.InverseTransformPoint(corner);
                if (!hasBounds)
                {
                    localBounds = new Bounds(localCorner, Vector3.zero);
                    hasBounds = true;
                    continue;
                }

                localBounds.Encapsulate(localCorner);
            }
        }
    }
}
