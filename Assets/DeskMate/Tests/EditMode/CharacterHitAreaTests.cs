using NUnit.Framework;
using UnityEngine;

namespace DeskMate.Tests
{
    public sealed class CharacterHitAreaTests
    {
        [Test]
        public void ColliderHitAreaUsesScreenPosition()
        {
            Camera camera = CreateCamera();
            var hitObject = new GameObject("collider-hit-area-test");
            var collider = hitObject.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;
            var hitArea = hitObject.AddComponent<CharacterHitArea>();
            hitArea.Initialize(camera);

            Vector2 center = camera.WorldToScreenPoint(Vector3.zero);
            Vector2 outside = camera.WorldToScreenPoint(new Vector3(4f, 4f, 0f));

            Assert.IsTrue(hitArea.IsPointerInside(center));
            Assert.IsFalse(hitArea.IsPointerInside(outside));

            Object.DestroyImmediate(hitObject);
            Object.DestroyImmediate(camera.gameObject);
        }

        [Test]
        public void RectTransformHitAreaUsesScreenPosition()
        {
            var uiObject = new GameObject("rect-hit-area-test");
            var rectTransform = uiObject.AddComponent<RectTransform>();
            rectTransform.position = new Vector3(400f, 300f, 0f);
            rectTransform.sizeDelta = new Vector2(100f, 80f);
            var hitArea = uiObject.AddComponent<CharacterHitArea>();

            Assert.IsTrue(hitArea.IsPointerInside(new Vector2(400f, 300f)));
            Assert.IsFalse(hitArea.IsPointerInside(new Vector2(20f, 20f)));

            Object.DestroyImmediate(uiObject);
        }

        [Test]
        public void FallbackBoundsAreUsedWhenNoColliderOrRectTransformExists()
        {
            Camera camera = CreateCamera();
            var hitObject = new GameObject("fallback-hit-area-test");
            var hitArea = hitObject.AddComponent<CharacterHitArea>();
            hitArea.Initialize(camera);
            hitArea.ConfigureFallbackBounds(new Vector2(2f, 2f), Vector2.zero);

            Vector2 center = camera.WorldToScreenPoint(Vector3.zero);
            Vector2 outside = camera.WorldToScreenPoint(new Vector3(3f, 0f, 0f));

            Assert.IsTrue(hitArea.IsPointerInside(center));
            Assert.IsFalse(hitArea.IsPointerInside(outside));

            Object.DestroyImmediate(hitObject);
            Object.DestroyImmediate(camera.gameObject);
        }

        private static Camera CreateCamera()
        {
            var cameraObject = new GameObject("hit-area-test-camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.pixelRect = new Rect(0f, 0f, 800f, 600f);
            camera.transform.position = new Vector3(0f, 0f, -10f);
            return camera;
        }
    }
}
