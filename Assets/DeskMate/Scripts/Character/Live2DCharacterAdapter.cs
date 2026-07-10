using System.Collections.Generic;
using UnityEngine;

namespace DeskMate
{
    public sealed class Live2DCharacterAdapter : MonoBehaviour
    {
        private readonly HashSet<string> warningKeys = new HashSet<string>();

        [SerializeField] private Live2DModelController modelController;

        private void Awake()
        {
            if (modelController == null)
            {
                modelController = GetComponent<Live2DModelController>();
            }
        }

        public void Initialize(Live2DModelController controller)
        {
            modelController = controller != null ? controller : modelController;
            if (modelController == null)
            {
                modelController = GetComponent<Live2DModelController>();
            }
        }

        public void OnCharacterStateChanged(CharacterState state)
        {
            switch (state)
            {
                case CharacterState.Hovered:
                case CharacterState.WatchingMouse:
                    PlayHover();
                    break;
                case CharacterState.Clicked:
                    PlayClick();
                    break;
                case CharacterState.Dragging:
                    PlayDrag();
                    break;
                case CharacterState.Working:
                case CharacterState.TypingWithUser:
                    PlayTyping();
                    break;
                case CharacterState.FocusCountdown:
                    PlayFocusStart();
                    break;
                case CharacterState.SessionComplete:
                    PlayFocusComplete();
                    break;
                default:
                    PlayIdle();
                    break;
            }
        }

        public void PlayIdle()
        {
            Play("idle", "neutral");
        }

        public void PlayHover()
        {
            Play("hover", "happy");
        }

        public void PlayClick()
        {
            Play("click", "surprised");
        }

        public void PlayDrag()
        {
            Play("drag", "surprised");
        }

        public void PlayTyping()
        {
            Play("typing", "focus");
        }

        public void PlayFocusStart()
        {
            Play("focus_start", "focus");
        }

        public void PlayFocusComplete()
        {
            Play("focus_end", "complete");
        }

        private void Play(string motionKey, string expressionKey)
        {
            if (modelController == null)
            {
                WarnOnce("missing-model", "[Live2DCharacterAdapter] Missing Live2DModelController. Ignoring character state.");
                return;
            }

            modelController.PlayMotion(motionKey);
            modelController.PlayExpression(expressionKey);
        }

        private void WarnOnce(string key, string message)
        {
            if (warningKeys.Add(key))
            {
                Debug.LogWarning(message, this);
            }
        }
    }
}
