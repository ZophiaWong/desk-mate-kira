using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace DeskMate.Tests
{
    public sealed class Live2DCharacterAdapterTests
    {
        [Test]
        public void HoveredStateMapsToHoverMotionAndHappyExpression()
        {
            var root = new GameObject("adapter-hover-test");
            var controller = root.AddComponent<Live2DModelController>();
            var adapter = root.AddComponent<Live2DCharacterAdapter>();
            adapter.Initialize(controller);

            adapter.OnCharacterStateChanged(CharacterState.Hovered);

            Assert.AreEqual("hover", controller.CurrentMotion);
            Assert.AreEqual("happy", controller.CurrentExpression);

            Object.DestroyImmediate(root);
        }

        [Test]
        public void WatchingMouseStateMapsToHoverMotionAndHappyExpression()
        {
            var root = new GameObject("adapter-watching-mouse-test");
            var controller = root.AddComponent<Live2DModelController>();
            var adapter = root.AddComponent<Live2DCharacterAdapter>();
            adapter.Initialize(controller);

            adapter.OnCharacterStateChanged(CharacterState.WatchingMouse);

            Assert.AreEqual("hover", controller.CurrentMotion);
            Assert.AreEqual("happy", controller.CurrentExpression);

            Object.DestroyImmediate(root);
        }

        [Test]
        public void ClickedStateMapsToClickMotionAndSurprisedExpression()
        {
            var root = new GameObject("adapter-click-test");
            var controller = root.AddComponent<Live2DModelController>();
            var adapter = root.AddComponent<Live2DCharacterAdapter>();
            adapter.Initialize(controller);

            adapter.OnCharacterStateChanged(CharacterState.Clicked);

            Assert.AreEqual("click", controller.CurrentMotion);
            Assert.AreEqual("surprised", controller.CurrentExpression);

            Object.DestroyImmediate(root);
        }

        [Test]
        public void DraggingStateMapsToDragMotionAndSurprisedExpression()
        {
            var root = new GameObject("adapter-drag-test");
            var controller = root.AddComponent<Live2DModelController>();
            var adapter = root.AddComponent<Live2DCharacterAdapter>();
            adapter.Initialize(controller);

            adapter.OnCharacterStateChanged(CharacterState.Dragging);

            Assert.AreEqual("drag", controller.CurrentMotion);
            Assert.AreEqual("surprised", controller.CurrentExpression);

            Object.DestroyImmediate(root);
        }

        [Test]
        public void FocusStatesMapToFocusSemanticKeys()
        {
            var root = new GameObject("adapter-focus-test");
            var controller = root.AddComponent<Live2DModelController>();
            var adapter = root.AddComponent<Live2DCharacterAdapter>();
            adapter.Initialize(controller);

            adapter.OnCharacterStateChanged(CharacterState.FocusCountdown);

            Assert.AreEqual("focus_start", controller.CurrentMotion);
            Assert.AreEqual("focus", controller.CurrentExpression);

            adapter.OnCharacterStateChanged(CharacterState.SessionComplete);

            Assert.AreEqual("focus_end", controller.CurrentMotion);
            Assert.AreEqual("complete", controller.CurrentExpression);

            Object.DestroyImmediate(root);
        }

        [Test]
        public void MissingModelControllerIsSafeNoOp()
        {
            var root = new GameObject("adapter-missing-controller-test");
            var adapter = root.AddComponent<Live2DCharacterAdapter>();

            LogAssert.Expect(LogType.Warning, "[Live2DCharacterAdapter] Missing Live2DModelController. Ignoring character state.");

            Assert.DoesNotThrow(() => adapter.OnCharacterStateChanged(CharacterState.Clicked));
            Assert.DoesNotThrow(() => adapter.OnCharacterStateChanged(CharacterState.Clicked));
            LogAssert.NoUnexpectedReceived();

            Object.DestroyImmediate(root);
        }

        [Test]
        public void DeskMateCharacterControllerRoutesStateChangesThroughAdapter()
        {
            var root = new GameObject("character-controller-adapter-test");
            var model = root.AddComponent<Live2DModelController>();
            root.AddComponent<Live2DCharacterAdapter>();
            var characterController = root.AddComponent<DeskMateCharacterController>();
            var stateMachine = new CharacterStateMachine();
            characterController.Initialize(stateMachine);

            stateMachine.RequestState(CharacterState.Clicked);

            Assert.AreEqual("click", model.CurrentMotion);
            Assert.AreEqual("surprised", model.CurrentExpression);

            Object.DestroyImmediate(root);
        }
    }
}
