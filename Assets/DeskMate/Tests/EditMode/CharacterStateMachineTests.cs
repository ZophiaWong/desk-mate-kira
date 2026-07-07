using NUnit.Framework;
using DeskMate;

namespace DeskMate.Tests
{
    public sealed class CharacterStateMachineTests
    {
        [Test]
        public void RequestStateChangesCurrentStateAndRaisesEvent()
        {
            var stateMachine = new CharacterStateMachine();
            CharacterState previous = CharacterState.Idle;
            CharacterState next = CharacterState.Idle;

            stateMachine.StateChanged += (oldState, newState) =>
            {
                previous = oldState;
                next = newState;
            };

            bool changed = stateMachine.RequestState(CharacterState.Hovered);

            Assert.IsTrue(changed);
            Assert.AreEqual(CharacterState.Idle, previous);
            Assert.AreEqual(CharacterState.Hovered, next);
            Assert.AreEqual(CharacterState.Hovered, stateMachine.CurrentState);
        }

        [Test]
        public void RequestSameStateDoesNotRaiseDuplicateEvent()
        {
            var stateMachine = new CharacterStateMachine();
            var eventCount = 0;
            stateMachine.RequestState(CharacterState.Hovered);
            stateMachine.StateChanged += (_, _) => eventCount++;

            bool changed = stateMachine.RequestState(CharacterState.Hovered);

            Assert.IsFalse(changed);
            Assert.AreEqual(0, eventCount);
        }
    }
}
