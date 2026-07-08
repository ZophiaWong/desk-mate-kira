using NUnit.Framework;
using UnityEngine;

namespace DeskMate.Tests
{
    public sealed class Live2DAssetRegistryTests
    {
        [Test]
        public void GetMotionReturnsConfiguredClipBySemanticKey()
        {
            var registry = ScriptableObject.CreateInstance<Live2DAssetRegistry>();
            var clip = new AnimationClip();

            registry.SetMotion("idle", clip);

            Assert.AreSame(clip, registry.GetMotion("idle"));
            Assert.IsTrue(registry.HasMotion("idle"));

            Object.DestroyImmediate(clip);
            Object.DestroyImmediate(registry);
        }

        [Test]
        public void ResolveMotionKeyFallsBackToIdleForMissingOrBlankKeys()
        {
            var registry = ScriptableObject.CreateInstance<Live2DAssetRegistry>();

            Assert.AreEqual("idle", registry.ResolveMotionKey("missing"));
            Assert.AreEqual("idle", registry.ResolveMotionKey(" "));
            Assert.IsNull(registry.GetMotion("missing"));

            Object.DestroyImmediate(registry);
        }

        [Test]
        public void GetExpressionReturnsConfiguredObjectBySemanticKey()
        {
            var registry = ScriptableObject.CreateInstance<Live2DAssetRegistry>();
            var expression = ScriptableObject.CreateInstance<TestExpressionAsset>();

            registry.SetExpression("happy", expression);

            Assert.AreSame(expression, registry.GetExpression("happy"));
            Assert.IsTrue(registry.HasExpression("happy"));

            Object.DestroyImmediate(expression);
            Object.DestroyImmediate(registry);
        }

        [Test]
        public void ResolveExpressionKeyFallsBackToNeutralForMissingOrBlankKeys()
        {
            var registry = ScriptableObject.CreateInstance<Live2DAssetRegistry>();

            Assert.AreEqual("neutral", registry.ResolveExpressionKey("missing"));
            Assert.AreEqual("neutral", registry.ResolveExpressionKey(null));
            Assert.IsNull(registry.GetExpression("missing"));

            Object.DestroyImmediate(registry);
        }

        private sealed class TestExpressionAsset : ScriptableObject
        {
        }
    }
}
