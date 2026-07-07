using System;

namespace DeskMate
{
    public sealed class CharacterStateMachine
    {
        public CharacterState CurrentState { get; private set; } = CharacterState.Idle;

        public event Action<CharacterState, CharacterState> StateChanged;

        public bool RequestState(CharacterState nextState)
        {
            if (nextState == CurrentState)
            {
                return false;
            }

            CharacterState previousState = CurrentState;
            CurrentState = nextState;
            StateChanged?.Invoke(previousState, nextState);
            return true;
        }

        public void Reset()
        {
            RequestState(CharacterState.Idle);
        }
    }
}
