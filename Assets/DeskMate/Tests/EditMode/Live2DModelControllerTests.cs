using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.TestTools;

namespace DeskMate.Tests
{
    public sealed class Live2DModelControllerTests
    {
        [Test]
        public void CreatesPlaceholderVisualRootWhenNoRealModelIsAssigned()
        {
            var root = new GameObject("model-controller-test");
            var controller = root.AddComponent<Live2DModelController>();

            Assert.IsNotNull(controller.VisualRoot);
            Assert.IsTrue(controller.IsReady);

            Object.DestroyImmediate(root);
        }

        [Test]
        public void PlayExpressionDelegatesToCurrentExpression()
        {
            var root = new GameObject("expression-test");
            var controller = root.AddComponent<Live2DModelController>();

            controller.PlayExpression("happy");

            Assert.AreEqual("happy", controller.CurrentExpression);

            Object.DestroyImmediate(root);
        }

        [Test]
        public void SetVisibleTogglesVisualRoot()
        {
            var root = new GameObject("visibility-test");
            var controller = root.AddComponent<Live2DModelController>();

            controller.SetVisible(false);

            Assert.IsFalse(controller.VisualRoot.gameObject.activeSelf);

            controller.SetVisible(true);

            Assert.IsTrue(controller.VisualRoot.gameObject.activeSelf);

            Object.DestroyImmediate(root);
        }

        [Test]
        public void MissingRegistryAndAssetsDoNotThrow()
        {
            var root = new GameObject("missing-assets-test");
            var controller = root.AddComponent<Live2DModelController>();

            Assert.DoesNotThrow(() => controller.PlayMotion("click"));
            Assert.DoesNotThrow(() => controller.PlayExpression("surprised"));
            Assert.AreEqual("click", controller.CurrentMotion);
            Assert.AreEqual("surprised", controller.CurrentExpression);

            Object.DestroyImmediate(root);
        }

        [Test]
        public void RegistryMissingMotionFallsBackToIdle()
        {
            var root = new GameObject("motion-fallback-test");
            var controller = root.AddComponent<Live2DModelController>();
            var registry = ScriptableObject.CreateInstance<Live2DAssetRegistry>();
            var idleClip = new AnimationClip();
            registry.SetMotion("idle", idleClip);

            controller.Configure(registry);
            controller.PlayMotion("click");

            Assert.AreEqual("idle", controller.CurrentMotion);

            Object.DestroyImmediate(idleClip);
            Object.DestroyImmediate(registry);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void MissingMotionWarningIsEmittedOnlyOnce()
        {
            var root = new GameObject("motion-warning-test");
            var controller = root.AddComponent<Live2DModelController>();
            var registry = ScriptableObject.CreateInstance<Live2DAssetRegistry>();
            var idleClip = new AnimationClip();
            registry.SetMotion("idle", idleClip);
            controller.Configure(registry);

            LogAssert.Expect(LogType.Warning, "[Live2DModelController] Missing motion: click. Falling back to idle.");

            controller.PlayMotion("click");
            controller.PlayMotion("click");

            LogAssert.NoUnexpectedReceived();

            Object.DestroyImmediate(idleClip);
            Object.DestroyImmediate(registry);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void LegacyAnimationReceivesConfiguredMotionClip()
        {
            var root = new GameObject("legacy-animation-test");
            var controller = root.AddComponent<Live2DModelController>();
            var animation = root.AddComponent<Animation>();
            var registry = ScriptableObject.CreateInstance<Live2DAssetRegistry>();
            var idleClip = new AnimationClip { legacy = true };
            registry.SetMotion("idle", idleClip);

            controller.Configure(registry, root.transform, null, animation);
            controller.PlayMotion("idle");

            Assert.IsNotNull(animation.GetClip("idle"));
            Assert.AreEqual("idle", controller.CurrentMotion);

            Object.DestroyImmediate(idleClip);
            Object.DestroyImmediate(registry);
            Object.DestroyImmediate(root);
        }

        [Test]
        public void AnimatorPlaybackUsesSemanticMotionStateWhenControllerIsConfigured()
        {
            const string controllerPath = "Assets/DeskMate/Tests/EditMode/TempAnimatorPlayback.controller";

            AssetDatabase.DeleteAsset(controllerPath);

            var root = new GameObject("animator-playback-test");
            var controller = root.AddComponent<Live2DModelController>();
            var animator = root.AddComponent<Animator>();
            var registry = ScriptableObject.CreateInstance<Live2DAssetRegistry>();
            var idleClip = new AnimationClip();
            registry.SetMotion("idle", idleClip);

            AnimatorController animatorController = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            AnimatorState idleState = animatorController.layers[0].stateMachine.AddState("idle");
            idleState.motion = idleClip;
            animatorController.layers[0].stateMachine.defaultState = idleState;
            animator.runtimeAnimatorController = animatorController;

            controller.Configure(registry, root.transform, animator, null);
            controller.PlayMotion("idle");

            Assert.AreEqual("idle", controller.CurrentMotion);
            LogAssert.NoUnexpectedReceived();

            Object.DestroyImmediate(idleClip);
            Object.DestroyImmediate(registry);
            Object.DestroyImmediate(root);
            AssetDatabase.DeleteAsset(controllerPath);
        }
    }
}
