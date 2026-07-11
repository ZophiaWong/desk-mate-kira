using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using DeskMate;
using Kirurobo;

namespace DeskMate.Tests
{
    public sealed class DesktopCompanionFlowTests
    {
        [UnityTest]
        public IEnumerator FocusFlowUpdatesCharacterAudioAndBubbleState()
        {
            var root = new GameObject("test-app");
            var sound = root.AddComponent<SoundManager>();
            var bubble = root.AddComponent<BubbleTextManager>();
            bubble.SetCatalog(DialogueCatalog.CreateDefault());

            var stateMachine = new CharacterStateMachine();
            var behavior = new BehaviorEngine(stateMachine);
            var focus = new FocusSessionEngine();

            focus.Started += _ =>
            {
                sound.PlayEvent(SoundManager.FocusStartEvent);
                bubble.ShowLine("focus_started");
                behavior.Handle(new ActivityEvent(ActivityEventType.FocusStarted, Time.time));
            };
            focus.Completed += _ =>
            {
                sound.PlayEvent(SoundManager.FocusEndEvent);
                bubble.ShowLine("focus_completed");
                behavior.Handle(new ActivityEvent(ActivityEventType.FocusCompleted, Time.time));
            };

            focus.StartSession(0.05f);
            yield return null;

            Assert.AreEqual(SoundManager.FocusStartEvent, sound.LastPlayedEventId);
            Assert.AreEqual(CharacterState.FocusCountdown, stateMachine.CurrentState);
            Assert.AreEqual("开始吧，我坐好了。", bubble.CurrentText);

            focus.Tick(1f);
            yield return null;

            Assert.AreEqual(SoundManager.FocusEndEvent, sound.LastPlayedEventId);
            Assert.AreEqual(CharacterState.SessionComplete, stateMachine.CurrentState);
            Assert.AreEqual("完成。休息一下。", bubble.CurrentText);

            Object.DestroyImmediate(root);
        }

        [UnityTest]
        public IEnumerator DesktopCompanionAppCreatesCanvasDebugControls()
        {
            var root = new GameObject("test-desktop-companion-app");
            root.AddComponent<DesktopCompanionApp>();

            yield return null;

            GameObject debugControls = GameObject.Find("Debug Controls");
            Assert.IsNotNull(debugControls);
            Assert.IsNotNull(debugControls.GetComponent<RectTransform>());
            Assert.GreaterOrEqual(debugControls.GetComponentsInChildren<UnityEngine.UI.Button>(true).Length, 2);
            Assert.GreaterOrEqual(debugControls.GetComponentsInChildren<UnityEngine.UI.Toggle>(true).Length, 2);

            Object.DestroyImmediate(root);
        }

        [UnityTest]
        public IEnumerator DesktopCompanionAppCreatesLive2DBridgeAndConfiguredEpsilonModel()
        {
            var root = new GameObject("test-live2d-bridge-app");
            root.AddComponent<DesktopCompanionApp>();

            yield return null;

            GameObject character = GameObject.Find("DeskMate Character");
            Assert.IsNotNull(character);

            var model = character.GetComponent<Live2DModelController>();
            var adapter = character.GetComponent<Live2DCharacterAdapter>();
            Assert.IsNotNull(model);
            Assert.IsNotNull(adapter);
            Assert.IsTrue(model.IsReady);
            Assert.IsNotNull(model.VisualRoot);
            Assert.That(model.VisualRoot.name, Does.Contain("Epsilon_free"));
            Assert.AreEqual("idle", model.CurrentMotion);
            Assert.AreEqual("neutral", model.CurrentExpression);

            Object.DestroyImmediate(root);
        }

        [UnityTest]
        public IEnumerator DesktopCompanionAppCreatesDesktopInteractionLoopForConfiguredModel()
        {
            var root = new GameObject("test-live2d-interaction-app");
            root.AddComponent<DesktopCompanionApp>();

            yield return null;

            GameObject character = GameObject.Find("DeskMate Character");
            Assert.IsNotNull(character);

            var model = character.GetComponent<Live2DModelController>();
            Assert.IsNotNull(model);

            var hitArea = Object.FindAnyObjectByType<CharacterHitArea>();
            Assert.IsNotNull(hitArea);
            Assert.IsTrue(hitArea.transform.IsChildOf(model.VisualRoot));
            Assert.IsNotNull(
                hitArea.GetComponent<Collider2D>(),
                "The desktop interaction loop requires a Collider2D-backed CharacterHitArea for the configured model.");

            var interaction = Object.FindAnyObjectByType<DesktopInteractionController>();
            Assert.IsNotNull(interaction);
            Assert.IsNull(Object.FindAnyObjectByType<CharacterInteractionController>());

            Object.DestroyImmediate(root);
        }

        [UnityTest]
        public IEnumerator DesktopInteractionControllerClickAndDragRouteThroughLive2DAdapter()
        {
            var root = new GameObject("test-live2d-desktop-interaction-app");
            root.AddComponent<DesktopCompanionApp>();

            yield return null;

            GameObject character = GameObject.Find("DeskMate Character");
            Assert.IsNotNull(character);

            var model = character.GetComponent<Live2DModelController>();
            var interaction = Object.FindAnyObjectByType<DesktopInteractionController>();
            var hitArea = Object.FindAnyObjectByType<CharacterHitArea>();
            Camera camera = Camera.main;
            Assert.IsNotNull(model);
            Assert.IsNotNull(interaction);
            Assert.IsNotNull(hitArea);
            Assert.IsNotNull(camera);

            Vector2 center = camera.WorldToScreenPoint(hitArea.transform.position);
            interaction.ProcessPointer(center, true, true, false, Time.unscaledTime);
            interaction.ProcessPointer(center, false, false, true, Time.unscaledTime + 0.1f);

            Assert.AreEqual("click", model.CurrentMotion);

            Vector2 dragTarget = center + new Vector2(40f, 0f);
            interaction.ProcessPointer(center, true, true, false, Time.unscaledTime + 0.2f);
            interaction.ProcessPointer(dragTarget, false, true, false, Time.unscaledTime + 0.3f);

            Assert.AreEqual("drag", model.CurrentMotion);

            Object.DestroyImmediate(root);
        }

        [UnityTest]
        public IEnumerator DesktopInteractionControllerDragMovesConfiguredModelVisualRoot()
        {
            var root = new GameObject("test-live2d-drag-visual-root-app");
            root.AddComponent<DesktopCompanionApp>();

            yield return null;

            GameObject character = GameObject.Find("DeskMate Character");
            Assert.IsNotNull(character);

            var model = character.GetComponent<Live2DModelController>();
            var interaction = Object.FindAnyObjectByType<DesktopInteractionController>();
            var hitArea = Object.FindAnyObjectByType<CharacterHitArea>();
            Camera camera = Camera.main;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.VisualRoot);
            Assert.IsNotNull(interaction);
            Assert.IsNotNull(hitArea);
            Assert.IsNotNull(camera);

            Vector3 initialVisualLocalPosition = model.VisualRoot.localPosition;
            Vector3 initialHitAreaWorldPosition = hitArea.transform.position;
            Vector2 center = camera.WorldToScreenPoint(hitArea.transform.position);
            Vector2 dragTarget = center + new Vector2(64f, 0f);

            interaction.ProcessPointer(center, true, true, false, Time.unscaledTime);
            interaction.ProcessPointer(dragTarget, false, true, false, Time.unscaledTime + 0.1f);

            Assert.Greater(model.VisualRoot.localPosition.x, initialVisualLocalPosition.x);
            Assert.Greater(hitArea.transform.position.x, initialHitAreaWorldPosition.x);

            Object.DestroyImmediate(root);
        }

        [UnityTest]
        public IEnumerator BubbleTextFollowsConfiguredModelVisualRoot()
        {
            var root = new GameObject("test-live2d-bubble-follow-app");
            var app = root.AddComponent<DesktopCompanionApp>();

            yield return null;

            GameObject character = GameObject.Find("DeskMate Character");
            var bubbleView = root.GetComponentInChildren<BubbleTextView>(true);
            Assert.IsNotNull(character);
            Assert.IsNotNull(bubbleView);

            var model = character.GetComponent<Live2DModelController>();
            var bubbleRect = bubbleView.GetComponent<RectTransform>();
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.VisualRoot);
            Assert.IsNotNull(bubbleRect);

            app.HandleActivity(ActivityEventType.MouseHover);
            yield return null;

            Vector3 initialBubblePosition = bubbleRect.position;
            model.VisualRoot.localPosition += new Vector3(1f, 0f, 0f);

            yield return null;

            Assert.Greater(bubbleRect.position.x, initialBubblePosition.x);

            Object.DestroyImmediate(root);
        }

        [UnityTest]
        public IEnumerator DesktopCompanionAppUsesPlaceholderWhenConfigIsDisabled()
        {
            var disabledConfig = ScriptableObject.CreateInstance<Live2DCharacterConfig>();
            disabledConfig.Configure(false, null, null, Vector3.zero, Vector3.one, false, null);

            var root = new GameObject("test-disabled-live2d-config-app");
            root.SetActive(false);
            var app = root.AddComponent<DesktopCompanionApp>();
            app.Initialize(disabledConfig);
            root.SetActive(true);

            yield return null;

            GameObject character = GameObject.Find("DeskMate Character");
            Assert.IsNotNull(character);

            var model = character.GetComponent<Live2DModelController>();
            Assert.IsNotNull(model);
            Assert.IsTrue(model.IsReady);
            Assert.AreEqual("Generated Live2D Placeholder", model.VisualRoot.name);

            Object.DestroyImmediate(disabledConfig);
            Object.DestroyImmediate(root);
        }

        [UnityTest]
        public IEnumerator DesktopCompanionAppClickActivityPlaysClickMotionWithoutCrash()
        {
            var root = new GameObject("test-live2d-click-app");
            var app = root.AddComponent<DesktopCompanionApp>();

            yield return null;

            GameObject character = GameObject.Find("DeskMate Character");
            Assert.IsNotNull(character);

            var model = character.GetComponent<Live2DModelController>();
            Assert.IsNotNull(model);

            Assert.DoesNotThrow(() => app.HandleActivity(ActivityEventType.MouseClick));
            yield return null;

            Assert.AreEqual("click", model.CurrentMotion);

            Object.DestroyImmediate(root);
        }

        [UnityTest]
        public IEnumerator UniWindowBridgeCreatesControllerWhenSceneDoesNotContainOne()
        {
            foreach (UniWindowController existing in Object.FindObjectsByType<UniWindowController>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(existing.gameObject);
            }

            yield return null;

            var bridge = new UniWindowDesktopNativeBridge(new StubDesktopNativeBridge());
            bridge.SetTransparentWindow(true);

            yield return null;

            Assert.IsNotNull(Object.FindAnyObjectByType<UniWindowController>());

            foreach (UniWindowController existing in Object.FindObjectsByType<UniWindowController>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(existing.gameObject);
            }
        }
    }
}
