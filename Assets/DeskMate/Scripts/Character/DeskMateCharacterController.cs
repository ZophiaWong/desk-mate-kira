using UnityEngine;

namespace DeskMate
{
    public sealed class DeskMateCharacterController : MonoBehaviour
    {
        [SerializeField] private Live2DModelController modelController;
        [SerializeField] private Live2DCharacterAdapter live2DAdapter;

        public CharacterStateMachine StateMachine { get; private set; }

        private void Awake()
        {
            if (modelController == null)
            {
                modelController = GetComponent<Live2DModelController>();
            }

            if (live2DAdapter == null)
            {
                live2DAdapter = GetComponent<Live2DCharacterAdapter>();
            }

            Initialize(new CharacterStateMachine());
        }

        public void Initialize(CharacterStateMachine stateMachine)
        {
            if (StateMachine != null)
            {
                StateMachine.StateChanged -= OnStateChanged;
            }

            StateMachine = stateMachine;
            if (live2DAdapter == null)
            {
                live2DAdapter = GetComponent<Live2DCharacterAdapter>();
            }

            live2DAdapter?.Initialize(modelController);
            StateMachine.StateChanged += OnStateChanged;
            ApplyState(StateMachine.CurrentState);
        }

        private void OnDestroy()
        {
            if (StateMachine != null)
            {
                StateMachine.StateChanged -= OnStateChanged;
            }
        }

        private void OnStateChanged(CharacterState previous, CharacterState next)
        {
            ApplyState(next);
        }

        private void ApplyState(CharacterState state)
        {
            if (live2DAdapter != null)
            {
                live2DAdapter.OnCharacterStateChanged(state);
                return;
            }

            if (modelController == null)
            {
                return;
            }

            switch (state)
            {
                case CharacterState.Hovered:
                case CharacterState.WatchingMouse:
                    modelController.SetExpression("hovered");
                    modelController.PlayMotion("watching_mouse");
                    break;
                case CharacterState.Clicked:
                    modelController.SetExpression("clicked");
                    modelController.PlayMotion("clicked");
                    break;
                case CharacterState.Dragging:
                    modelController.SetExpression("hovered");
                    modelController.PlayMotion("dragging");
                    break;
                case CharacterState.Working:
                case CharacterState.TypingWithUser:
                case CharacterState.FocusCountdown:
                    modelController.SetExpression("focus");
                    modelController.PlayMotion("working");
                    break;
                case CharacterState.SessionComplete:
                    modelController.SetExpression("complete");
                    modelController.PlayMotion("session_complete");
                    break;
                default:
                    modelController.SetExpression("neutral");
                    modelController.PlayMotion("idle");
                    break;
            }
        }
    }
}
