using NUnit.Framework;
using UnityEngine;

namespace DeskMate.Tests
{
    public sealed class Live2DDebugTesterTests
    {
        [Test]
        public void TriggerDebugSlotInvokesSemanticMotionAndExpressionCalls()
        {
            var root = new GameObject("debug-tester-test");
            var controller = root.AddComponent<Live2DModelController>();
            var tester = root.AddComponent<Live2DDebugTester>();
            tester.Initialize(controller);

            tester.TriggerDebugSlot(2);
            Assert.AreEqual("hover", controller.CurrentMotion);

            tester.TriggerDebugSlot(5);
            Assert.AreEqual("happy", controller.CurrentExpression);

            Object.DestroyImmediate(root);
        }

        [Test]
        public void TriggerDebugSlotWithoutModelControllerIsSafeNoOp()
        {
            var root = new GameObject("debug-tester-missing-controller-test");
            var tester = root.AddComponent<Live2DDebugTester>();

            Assert.DoesNotThrow(() => tester.TriggerDebugSlot(3));

            Object.DestroyImmediate(root);
        }
    }
}
