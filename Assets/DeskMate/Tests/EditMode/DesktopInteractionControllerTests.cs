using NUnit.Framework;
using UnityEngine;

namespace DeskMate.Tests
{
    public sealed class DesktopInteractionControllerTests
    {
        [Test]
        public void HoverEnterAndExitRouteThroughBehaviorEngine()
        {
            TestRig rig = CreateRig();

            rig.Controller.ProcessPointer(rig.CenterScreen, false, false, false, 0f);
            Assert.AreEqual(CharacterState.Hovered, rig.StateMachine.CurrentState);

            rig.Controller.ProcessPointer(rig.OutsideScreen, false, false, false, 0.1f);
            Assert.AreEqual(CharacterState.Idle, rig.StateMachine.CurrentState);

            rig.Destroy();
        }

        [Test]
        public void ClickDoesNotBecomeDragBeforeThresholdAndReturnsToBaseState()
        {
            TestRig rig = CreateRig();

            rig.Controller.ProcessPointer(rig.CenterScreen, true, true, false, 0f);
            rig.Controller.ProcessPointer(rig.CenterScreen + new Vector2(3f, 0f), false, true, false, 0.1f);
            rig.Controller.ProcessPointer(rig.CenterScreen + new Vector2(3f, 0f), false, false, true, 0.2f);

            Assert.AreEqual(CharacterState.Clicked, rig.StateMachine.CurrentState);

            rig.Controller.ProcessPointer(rig.OutsideScreen, false, false, false, 0.8f);
            Assert.AreEqual(CharacterState.Idle, rig.StateMachine.CurrentState);

            rig.Destroy();
        }

        [Test]
        public void DraggingMovesCharacterRootAndDragEndReturnsToIdle()
        {
            TestRig rig = CreateRig();
            Vector3 initialPosition = rig.CharacterRoot.position;
            Vector2 dragScreen = rig.CenterScreen + new Vector2(40f, 0f);

            rig.Controller.ProcessPointer(rig.CenterScreen, true, true, false, 0f);
            rig.Controller.ProcessPointer(dragScreen, false, true, false, 0.1f);

            Assert.AreEqual(CharacterState.Dragging, rig.StateMachine.CurrentState);
            Assert.Greater(rig.CharacterRoot.position.x, initialPosition.x);

            rig.Controller.ProcessPointer(dragScreen, false, false, true, 0.2f);
            Assert.AreEqual(CharacterState.Idle, rig.StateMachine.CurrentState);

            rig.Destroy();
        }

        [Test]
        public void DragEndReturnsToFocusCountdownWhenFocusIsActive()
        {
            TestRig rig = CreateRig(true);
            Vector2 dragScreen = rig.CenterScreen + new Vector2(40f, 0f);

            rig.Controller.ProcessPointer(rig.CenterScreen, true, true, false, 0f);
            rig.Controller.ProcessPointer(dragScreen, false, true, false, 0.1f);
            rig.Controller.ProcessPointer(dragScreen, false, false, true, 0.2f);

            Assert.AreEqual(CharacterState.FocusCountdown, rig.StateMachine.CurrentState);

            rig.Destroy();
        }

        [Test]
        public void MouseDownOutsideHitAreaDoesNotTriggerInteraction()
        {
            TestRig rig = CreateRig();

            rig.Controller.ProcessPointer(rig.OutsideScreen, true, true, false, 0f);
            rig.Controller.ProcessPointer(rig.OutsideScreen + new Vector2(40f, 0f), false, true, false, 0.1f);
            rig.Controller.ProcessPointer(rig.OutsideScreen + new Vector2(40f, 0f), false, false, true, 0.2f);

            Assert.AreEqual(CharacterState.Idle, rig.StateMachine.CurrentState);

            rig.Destroy();
        }

        private static TestRig CreateRig(bool focusActive = false)
        {
            var cameraObject = new GameObject("interaction-test-camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.pixelRect = new Rect(0f, 0f, 800f, 600f);
            camera.transform.position = new Vector3(0f, 0f, -10f);

            var character = new GameObject("interaction-test-character");
            var collider = character.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;
            var hitArea = character.AddComponent<CharacterHitArea>();
            hitArea.Initialize(camera);

            var stateMachine = new CharacterStateMachine();
            var behavior = new BehaviorEngine(stateMachine, () => focusActive);

            var controllerObject = new GameObject("interaction-test-controller");
            var controller = controllerObject.AddComponent<DesktopInteractionController>();
            controller.Initialize(hitArea, character.transform, camera, behavior, null, null);

            return new TestRig(
                camera,
                character.transform,
                controllerObject,
                controller,
                stateMachine,
                camera.WorldToScreenPoint(Vector3.zero),
                camera.WorldToScreenPoint(new Vector3(4f, 4f, 0f)));
        }

        private sealed class TestRig
        {
            private readonly Camera camera;
            private readonly Transform characterRoot;
            private readonly GameObject controllerObject;

            public TestRig(
                Camera camera,
                Transform characterRoot,
                GameObject controllerObject,
                DesktopInteractionController controller,
                CharacterStateMachine stateMachine,
                Vector2 centerScreen,
                Vector2 outsideScreen)
            {
                this.camera = camera;
                this.characterRoot = characterRoot;
                this.controllerObject = controllerObject;
                Controller = controller;
                StateMachine = stateMachine;
                CenterScreen = centerScreen;
                OutsideScreen = outsideScreen;
            }

            public DesktopInteractionController Controller { get; }
            public CharacterStateMachine StateMachine { get; }
            public Transform CharacterRoot => characterRoot;
            public Vector2 CenterScreen { get; }
            public Vector2 OutsideScreen { get; }

            public void Destroy()
            {
                Object.DestroyImmediate(controllerObject);
                Object.DestroyImmediate(characterRoot.gameObject);
                Object.DestroyImmediate(camera.gameObject);
            }
        }
    }
}
