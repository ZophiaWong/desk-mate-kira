using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace DeskMate.EditorTools
{
    public static class KiraLive2DConfigurator
    {
        public const string EpsilonPrefabPath = "Assets/DeskMate/Live2D/PlaceholderCharacter/epsilon_free/runtime/Epsilon_free.prefab";
        public const string RegistryPath = "Assets/DeskMate/Live2D/Registries/KiraLive2DAssetRegistry.asset";
        public const string AnimatorControllerPath = "Assets/DeskMate/Live2D/Generated/KiraEpsilonAnimator.controller";
        public const string ConfigAssetPath = "Assets/DeskMate/Resources/DeskMateCharacterConfig.asset";

        private const string GeneratedFolderPath = "Assets/DeskMate/Live2D/Generated";

        private static readonly SemanticAssetPath[] MotionMappings =
        {
            new SemanticAssetPath("idle", "Assets/DeskMate/Live2D/PlaceholderCharacter/epsilon_free/runtime/motion/Epsilon_idle_01.anim"),
            new SemanticAssetPath("hover", "Assets/DeskMate/Live2D/PlaceholderCharacter/epsilon_free/runtime/motion/Epsilon_m_01.anim"),
            new SemanticAssetPath("click", "Assets/DeskMate/Live2D/PlaceholderCharacter/epsilon_free/runtime/motion/Epsilon_m_02.anim"),
            new SemanticAssetPath("drag", "Assets/DeskMate/Live2D/PlaceholderCharacter/epsilon_free/runtime/motion/Epsilon_shake_01.anim"),
            new SemanticAssetPath("typing", "Assets/DeskMate/Live2D/PlaceholderCharacter/epsilon_free/runtime/motion/Epsilon_m_03.anim"),
            new SemanticAssetPath("focus_start", "Assets/DeskMate/Live2D/PlaceholderCharacter/epsilon_free/runtime/motion/Epsilon_m_04.anim"),
            new SemanticAssetPath("focus_end", "Assets/DeskMate/Live2D/PlaceholderCharacter/epsilon_free/runtime/motion/Epsilon_m_sp_01.anim"),
        };

        private static readonly SemanticAssetPath[] ExpressionMappings =
        {
            new SemanticAssetPath("neutral", "Assets/DeskMate/Live2D/PlaceholderCharacter/epsilon_free/runtime/expressions/Normal.exp3.asset"),
            new SemanticAssetPath("happy", "Assets/DeskMate/Live2D/PlaceholderCharacter/epsilon_free/runtime/expressions/Smile.exp3.asset"),
            new SemanticAssetPath("surprised", "Assets/DeskMate/Live2D/PlaceholderCharacter/epsilon_free/runtime/expressions/Surprised.exp3.asset"),
            new SemanticAssetPath("focus", "Assets/DeskMate/Live2D/PlaceholderCharacter/epsilon_free/runtime/expressions/Normal.exp3.asset"),
            new SemanticAssetPath("complete", "Assets/DeskMate/Live2D/PlaceholderCharacter/epsilon_free/runtime/expressions/Smile.exp3.asset"),
        };

        public static string[] RequiredMotionPaths => MotionMappings.Select(mapping => mapping.Path).ToArray();
        public static string[] RequiredExpressionPaths => ExpressionMappings.Select(mapping => mapping.Path).ToArray();

        [MenuItem("Tools/DeskMate/Live2D/Configure Kira From Epsilon Free")]
        public static void ConfigureKiraFromEpsilonFreeMenu()
        {
            KiraLive2DConfigurationResult result = ConfigureKiraFromEpsilonFree();
            if (!result.Success)
            {
                Debug.LogError($"[KiraLive2DConfigurator] {result.Error}");
                return;
            }

            Debug.Log("[KiraLive2DConfigurator] Kira is configured for Epsilon Free.");
        }

        public static KiraLive2DConfigurationResult ConfigureKiraFromEpsilonFree()
        {
            var result = new KiraLive2DConfigurationResult();
            GameObject modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EpsilonPrefabPath);
            if (modelPrefab == null)
            {
                return result.Fail($"Missing Epsilon prefab: {EpsilonPrefabPath}");
            }

            var motionClips = new Dictionary<string, AnimationClip>();
            foreach (SemanticAssetPath mapping in MotionMappings)
            {
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(mapping.Path);
                if (clip == null)
                {
                    return result.Fail($"Missing motion clip: {mapping.Path}");
                }

                motionClips[mapping.Key] = clip;
            }

            var expressions = new Dictionary<string, UnityEngine.Object>();
            foreach (SemanticAssetPath mapping in ExpressionMappings)
            {
                UnityEngine.Object expression = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(mapping.Path);
                if (expression == null)
                {
                    return result.Fail($"Missing expression asset: {mapping.Path}");
                }

                expressions[mapping.Key] = expression;
            }

            Live2DAssetRegistry registry = LoadOrCreateAsset<Live2DAssetRegistry>(RegistryPath);
            registry.ClearMappings();
            foreach (KeyValuePair<string, AnimationClip> mapping in motionClips)
            {
                registry.SetMotion(mapping.Key, mapping.Value);
            }

            foreach (KeyValuePair<string, UnityEngine.Object> mapping in expressions)
            {
                registry.SetExpression(mapping.Key, mapping.Value);
            }

            EditorUtility.SetDirty(registry);

            AnimatorController animatorController = GenerateAnimatorController(motionClips);
            Live2DCharacterConfig config = LoadOrCreateAsset<Live2DCharacterConfig>(ConfigAssetPath);
            config.Configure(true, modelPrefab, registry, Vector3.zero, Vector3.one, true, animatorController);
            EditorUtility.SetDirty(config);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            result.Success = true;
            result.ModelPrefab = modelPrefab;
            result.Registry = registry;
            result.AnimatorController = animatorController;
            result.Config = config;
            return result;
        }

        private static AnimatorController GenerateAnimatorController(Dictionary<string, AnimationClip> motionClips)
        {
            EnsureFolder(GeneratedFolderPath);

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimatorControllerPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(AnimatorControllerPath);
            }

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            var expectedKeys = new HashSet<string>(MotionMappings.Select(mapping => mapping.Key));
            foreach (ChildAnimatorState childState in stateMachine.states.ToArray())
            {
                if (!expectedKeys.Contains(childState.state.name))
                {
                    stateMachine.RemoveState(childState.state);
                }
            }

            AnimatorState idleState = null;
            for (int i = 0; i < MotionMappings.Length; i++)
            {
                SemanticAssetPath mapping = MotionMappings[i];
                AnimatorState state = FindState(stateMachine, mapping.Key);
                if (state == null)
                {
                    state = stateMachine.AddState(mapping.Key);
                }

                state.motion = motionClips[mapping.Key];
                SetStatePosition(stateMachine, state, new Vector3(200f + (i * 35f), i * 65f, 0f));

                if (mapping.Key == "idle")
                {
                    idleState = state;
                }
            }

            if (idleState != null)
            {
                stateMachine.defaultState = idleState;
            }

            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static AnimatorState FindState(AnimatorStateMachine stateMachine, string stateName)
        {
            foreach (ChildAnimatorState childState in stateMachine.states)
            {
                if (childState.state.name == stateName)
                {
                    return childState.state;
                }
            }

            return null;
        }

        private static void SetStatePosition(AnimatorStateMachine stateMachine, AnimatorState state, Vector3 position)
        {
            ChildAnimatorState[] childStates = stateMachine.states;
            for (int i = 0; i < childStates.Length; i++)
            {
                if (childStates[i].state == state)
                {
                    childStates[i].position = position;
                    stateMachine.states = childStates;
                    return;
                }
            }
        }

        private static T LoadOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            EnsureFolder(System.IO.Path.GetDirectoryName(path)?.Replace('\\', '/'));

            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureFolder(string folderPath)
        {
            if (string.IsNullOrEmpty(folderPath) || AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            string[] parts = folderPath.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }

        private readonly struct SemanticAssetPath
        {
            public SemanticAssetPath(string key, string path)
            {
                Key = key;
                Path = path;
            }

            public string Key { get; }
            public string Path { get; }
        }
    }

    public sealed class KiraLive2DConfigurationResult
    {
        public bool Success { get; set; }
        public string Error { get; private set; }
        public GameObject ModelPrefab { get; set; }
        public Live2DAssetRegistry Registry { get; set; }
        public AnimatorController AnimatorController { get; set; }
        public Live2DCharacterConfig Config { get; set; }

        public KiraLive2DConfigurationResult Fail(string error)
        {
            Error = error;
            Success = false;
            return this;
        }
    }
}
