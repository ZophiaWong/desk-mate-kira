using System;

namespace DeskMate
{
    public sealed class BehaviorEngine
    {
        private readonly CharacterStateMachine stateMachine;

        public BehaviorEngine(CharacterStateMachine stateMachine)
        {
            this.stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
        }

        public CharacterState Handle(ActivityEvent activityEvent)
        {
            CharacterState nextState = MapEvent(activityEvent.Type);
            stateMachine.RequestState(nextState);
            return nextState;
        }

        private static CharacterState MapEvent(ActivityEventType type)
        {
            switch (type)
            {
                case ActivityEventType.MouseNear:
                    return CharacterState.WatchingMouse;
                case ActivityEventType.MouseHover:
                    return CharacterState.Hovered;
                case ActivityEventType.MouseClick:
                    return CharacterState.Clicked;
                case ActivityEventType.DragStart:
                    return CharacterState.Dragging;
                case ActivityEventType.DragEnd:
                    return CharacterState.Idle;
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
    }
}
