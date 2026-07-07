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

            focus.Tick(0.05f);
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
