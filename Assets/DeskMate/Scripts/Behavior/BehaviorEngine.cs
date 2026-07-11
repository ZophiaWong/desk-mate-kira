using System;

namespace DeskMate
{
    public sealed class BehaviorEngine
    {
        private readonly CharacterStateMachine stateMachine;
        private readonly Func<bool> isFocusActive;

        public BehaviorEngine(CharacterStateMachine stateMachine)
            : this(stateMachine, null)
        {
        }

        public BehaviorEngine(CharacterStateMachine stateMachine, Func<bool> isFocusActive)
        {
            this.stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
            this.isFocusActive = isFocusActive;
        }

        public CharacterState Handle(ActivityEvent activityEvent)
        {
            CharacterState nextState = MapEvent(activityEvent.Type);
            stateMachine.RequestState(nextState);
            return nextState;
        }

        private CharacterState MapEvent(ActivityEventType type)
        {
            switch (type)
            {
                case ActivityEventType.MouseNear:
                    return CharacterState.WatchingMouse;
                case ActivityEventType.MouseHover:
                    return CharacterState.Hovered;
                case ActivityEventType.MouseHoverEnd:
                    return ResolveBaseState();
                case ActivityEventType.MouseClick:
                    return CharacterState.Clicked;
                case ActivityEventType.MouseClickEnd:
                    return ResolveBaseState();
                case ActivityEventType.DragStart:
                case ActivityEventType.Dragging:
                    return CharacterState.Dragging;
                case ActivityEventType.DragEnd:
                    return ResolveBaseState();
                case ActivityEventType.TypingStarted:
                    return CharacterState.Working;
                case ActivityEventType.TypingBurst:
                    return CharacterState.TypingWithUser;
                case ActivityEventType.FocusStarted:
                    return CharacterState.FocusCountdown;
                case ActivityEventType.FocusCompleted:
                    return CharacterState.SessionComplete;
                default:
                    return CharacterState.Idle;
            }
        }

        private CharacterState ResolveBaseState()
        {
            return isFocusActive != null && isFocusActive()
                ? CharacterState.FocusCountdown
                : CharacterState.Idle;
        }
    }
}
