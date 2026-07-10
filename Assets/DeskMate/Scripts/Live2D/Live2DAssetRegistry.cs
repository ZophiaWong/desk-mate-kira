using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeskMate
{
    [CreateAssetMenu(fileName = "Live2DAssetRegistry", menuName = "DeskMate/Live2D Asset Registry")]
    public sealed class Live2DAssetRegistry : ScriptableObject
    {
        [SerializeField] private List<MotionMapping> motionMappings = new List<MotionMapping>();
        [SerializeField] private List<ExpressionMapping> expressionMappings = new List<ExpressionMapping>();

        public AnimationClip GetMotion(string key)
        {
            MotionMapping mapping = FindMotion(NormalizeKey(key));
            return mapping != null ? mapping.clip : null;
        }

        public UnityEngine.Object GetExpression(string key)
        {
            ExpressionMapping mapping = FindExpression(NormalizeKey(key));
            return mapping != null ? mapping.asset : null;
        }

        public bool HasMotion(string key)
        {
            return GetMotion(key) != null;
        }

        public bool HasExpression(string key)
        {
            return GetExpression(key) != null;
        }

        public string ResolveMotionKey(string key, string fallbackKey = "idle")
        {
            string normalizedFallback = NormalizeKey(fallbackKey, "idle");
            string normalizedKey = NormalizeKey(key, normalizedFallback);
            if (HasMotion(normalizedKey))
            {
                return normalizedKey;
            }

            return normalizedFallback;
        }

        public string ResolveExpressionKey(string key, string fallbackKey = "neutral")
        {
            string normalizedFallback = NormalizeKey(fallbackKey, "neutral");
            string normalizedKey = NormalizeKey(key, normalizedFallback);
            if (HasExpression(normalizedKey))
            {
                return normalizedKey;
            }

            return normalizedFallback;
        }

        public void SetMotion(string key, AnimationClip clip)
        {
            string normalizedKey = NormalizeKey(key);
            if (string.IsNullOrEmpty(normalizedKey))
            {
                return;
            }

            MotionMapping mapping = FindMotionIncludingNull(normalizedKey);
            if (mapping == null)
            {
                motionMappings.Add(new MotionMapping(normalizedKey, clip));
                return;
            }

            mapping.clip = clip;
        }

        public void SetExpression(string key, UnityEngine.Object asset)
        {
            string normalizedKey = NormalizeKey(key);
            if (string.IsNullOrEmpty(normalizedKey))
            {
                return;
            }

            ExpressionMapping mapping = FindExpressionIncludingNull(normalizedKey);
            if (mapping == null)
            {
                expressionMappings.Add(new ExpressionMapping(normalizedKey, asset));
                return;
            }

            mapping.asset = asset;
        }

        public void ClearMappings()
        {
            motionMappings.Clear();
            expressionMappings.Clear();
        }

        private MotionMapping FindMotion(string normalizedKey)
        {
            MotionMapping mapping = FindMotionIncludingNull(normalizedKey);
            return mapping != null && mapping.clip != null ? mapping : null;
        }

        private MotionMapping FindMotionIncludingNull(string normalizedKey)
        {
            if (string.IsNullOrEmpty(normalizedKey))
            {
                return null;
            }

            for (int i = 0; i < motionMappings.Count; i++)
            {
                MotionMapping mapping = motionMappings[i];
                if (mapping != null && NormalizeKey(mapping.key) == normalizedKey)
                {
                    return mapping;
                }
            }

            return null;
        }

        private ExpressionMapping FindExpression(string normalizedKey)
        {
            ExpressionMapping mapping = FindExpressionIncludingNull(normalizedKey);
            return mapping != null && mapping.asset != null ? mapping : null;
        }

        private ExpressionMapping FindExpressionIncludingNull(string normalizedKey)
        {
            if (string.IsNullOrEmpty(normalizedKey))
            {
                return null;
            }

            for (int i = 0; i < expressionMappings.Count; i++)
            {
                ExpressionMapping mapping = expressionMappings[i];
                if (mapping != null && NormalizeKey(mapping.key) == normalizedKey)
                {
                    return mapping;
                }
            }

            return null;
        }

        private static string NormalizeKey(string key, string fallback = null)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return fallback;
            }

            return key.Trim().ToLowerInvariant();
        }

        [Serializable]
        private sealed class MotionMapping
        {
            public string key;
            public AnimationClip clip;

            public MotionMapping()
            {
            }

            public MotionMapping(string key, AnimationClip clip)
            {
                this.key = key;
                this.clip = clip;
            }
        }

        [Serializable]
        private sealed class ExpressionMapping
        {
            public string key;
            public UnityEngine.Object asset;

            public ExpressionMapping()
            {
            }

            public ExpressionMapping(string key, UnityEngine.Object asset)
            {
                this.key = key;
                this.asset = asset;
            }
        }
    }
}
