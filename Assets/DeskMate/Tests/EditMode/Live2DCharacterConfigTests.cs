using NUnit.Framework;
using UnityEngine;

namespace DeskMate.Tests
{
    public sealed class Live2DCharacterConfigTests
    {
        [Test]
        public void ConfigureStoresRuntimeReferencesAndPlacement()
        {
            var config = ScriptableObject.CreateInstance<Live2DCharacterConfig>();
            var prefab = new GameObject("epsilon-prefab");
            var registry = ScriptableObject.CreateInstance<Live2DAssetRegistry>();
            var animatorController = new AnimatorOverrideController();
            var position = new Vector3(1.25f, -0.5f, 0.2f);
            var scale = new Vector3(0.35f, 0.35f, 0.35f);

            config.Configure(true, prefab, registry, position, scale, true, animatorController);

            Assert.IsTrue(config.UseRealModel);
            Assert.AreSame(prefab, config.ModelPrefab);
            Assert.AreSame(registry, config.AssetRegistry);
            Assert.AreEqual(position, config.LocalPosition);
            Assert.AreEqual(scale, config.LocalScale);
            Assert.IsTrue(config.AddDebugTester);
            Assert.AreSame(animatorController, config.AnimatorController);

            Object.DestroyImmediate(animatorController);
            Object.DestroyImmediate(registry);
            Object.DestroyImmediate(prefab);
            Object.DestroyImmediate(config);
        }
    }
}
