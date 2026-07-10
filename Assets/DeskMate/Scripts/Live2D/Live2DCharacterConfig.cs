using UnityEngine;

namespace DeskMate
{
    [CreateAssetMenu(fileName = "DeskMateCharacterConfig", menuName = "DeskMate/Live2D Character Config")]
    public sealed class Live2DCharacterConfig : ScriptableObject
    {
        public const string ResourcesPath = "DeskMateCharacterConfig";

        [SerializeField] private bool useRealModel = true;
        [SerializeField] private GameObject modelPrefab;
        [SerializeField] private Live2DAssetRegistry assetRegistry;
        [SerializeField] private Vector3 localPosition = Vector3.zero;
        [SerializeField] private Vector3 localScale = Vector3.one;
        [SerializeField] private bool addDebugTester;
        [SerializeField] private RuntimeAnimatorController animatorController;

        public bool UseRealModel => useRealModel;
        public GameObject ModelPrefab => modelPrefab;
        public Live2DAssetRegistry AssetRegistry => assetRegistry;
        public Vector3 LocalPosition => localPosition;
        public Vector3 LocalScale => localScale;
        public bool AddDebugTester => addDebugTester;
        public RuntimeAnimatorController AnimatorController => animatorController;

        public void Configure(
            bool useRealModel,
            GameObject modelPrefab,
            Live2DAssetRegistry assetRegistry,
            Vector3 localPosition,
            Vector3 localScale,
            bool addDebugTester,
            RuntimeAnimatorController animatorController)
        {
            this.useRealModel = useRealModel;
            this.modelPrefab = modelPrefab;
            this.assetRegistry = assetRegistry;
            this.localPosition = localPosition;
            this.localScale = localScale;
            this.addDebugTester = addDebugTester;
            this.animatorController = animatorController;
        }
    }
}
