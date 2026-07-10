using System.Linq;
using DeskMate.EditorTools;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace DeskMate.Tests
{
    public sealed class KiraLive2DConfiguratorTests
    {
        [Test]
        public void ConfigureKiraFromEpsilonFreeCreatesExpectedRegistryConfigAndAnimator()
        {
            KiraLive2DConfigurationResult result = KiraLive2DConfigurator.ConfigureKiraFromEpsilonFree();

            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.ModelPrefab);
            Assert.IsNotNull(result.Registry);
            Assert.IsNotNull(result.AnimatorController);
            Assert.IsNotNull(result.Config);

            foreach (string key in new[] { "idle", "hover", "click", "drag", "typing", "focus_start", "focus_end" })
            {
                Assert.IsTrue(result.Registry.HasMotion(key), $"Missing motion mapping: {key}");
            }

            foreach (string key in new[] { "neutral", "happy", "surprised", "focus", "complete" })
            {
                Assert.IsTrue(result.Registry.HasExpression(key), $"Missing expression mapping: {key}");
            }

            Assert.AreSame(result.ModelPrefab, result.Config.ModelPrefab);
            Assert.AreSame(result.Registry, result.Config.AssetRegistry);
            Assert.AreSame(result.AnimatorController, result.Config.AnimatorController);
            Assert.IsTrue(result.Config.UseRealModel);

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(KiraLive2DConfigurator.AnimatorControllerPath);
            Assert.IsNotNull(controller);

            string[] stateNames = controller.layers[0].stateMachine.states.Select(state => state.state.name).ToArray();
            foreach (string stateName in new[] { "idle", "hover", "click", "focus_start", "focus_end" })
            {
                Assert.Contains(stateName, stateNames);
            }

            Assert.AreEqual("idle", controller.layers[0].stateMachine.defaultState.name);
        }

        [Test]
        public void ConfigureKiraFromEpsilonFreePreservesGeneratedAnimatorStateIds()
        {
            KiraLive2DConfigurator.ConfigureKiraFromEpsilonFree();
            AnimatorController beforeController = AssetDatabase.LoadAssetAtPath<AnimatorController>(KiraLive2DConfigurator.AnimatorControllerPath);
            string[] beforeStateIds = GetStateGlobalIds(beforeController);

            KiraLive2DConfigurator.ConfigureKiraFromEpsilonFree();
            AnimatorController afterController = AssetDatabase.LoadAssetAtPath<AnimatorController>(KiraLive2DConfigurator.AnimatorControllerPath);
            string[] afterStateIds = GetStateGlobalIds(afterController);

            CollectionAssert.AreEqual(beforeStateIds, afterStateIds);
        }

        [Test]
        public void EpsilonFreeSourceAssetsArePresent()
        {
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<GameObject>(KiraLive2DConfigurator.EpsilonPrefabPath));

            foreach (string path in KiraLive2DConfigurator.RequiredMotionPaths)
            {
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<AnimationClip>(path), path);
            }

            foreach (string path in KiraLive2DConfigurator.RequiredExpressionPaths)
            {
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<Object>(path), path);
            }
        }

        private static string[] GetStateGlobalIds(AnimatorController controller)
        {
            return controller.layers[0].stateMachine.states
                .OrderBy(child => child.state.name)
                .Select(child => GlobalObjectId.GetGlobalObjectIdSlow(child.state).ToString())
                .ToArray();
        }
    }
}
