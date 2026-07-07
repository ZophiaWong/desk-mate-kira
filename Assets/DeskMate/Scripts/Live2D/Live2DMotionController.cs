using UnityEngine;

namespace DeskMate
{
    public sealed class Live2DMotionController : MonoBehaviour
    {
        [SerializeField] private Live2DModelController modelController;

        private void Awake()
        {
            if (modelController == null)
            {
                modelController = GetComponent<Live2DModelController>();
            }
        }

        public void Play(string motionId)
        {
            modelController?.PlayMotion(motionId);
        }

        public void SetExpression(string expressionId)
        {
            modelController?.SetExpression(expressionId);
        }
    }
}
