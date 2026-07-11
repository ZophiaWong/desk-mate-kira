using NUnit.Framework;
using DeskMate;

namespace DeskMate.Tests
{
    public sealed class BehaviorEngineTests
    {
        [Test]
        public void ActivityEventsMapToCharacterStates()
        {
            var stateMachine = new CharacterStateMachine();
            var behavior = new BehaviorEngine(stateMachine);

            behavior.Handle(new ActivityEvent(ActivityEventType.MouseHover, 0f));
            Assert.AreEqual(CharacterState.Hovered, stateMachine.CurrentState);

            behavior.Handle(new ActivityEvent(ActivityEventType.MouseClick, 0.1f));
            Assert.AreEqual(CharacterState.Clicked, stateMachine.CurrentState);

            behavior.Handle(new ActivityEvent(ActivityEventType.DragStart, 0.2f));
            Assert.AreEqual(CharacterState.Dragging, stateMachine.CurrentState);

            behavior.Handle(new ActivityEvent(ActivityEventType.Dragging, 0.25f));
            Assert.AreEqual(CharacterState.Dragging, stateMachine.CurrentState);

            behavior.Handle(new ActivityEvent(ActivityEventType.MouseHoverEnd, 0.28f));
            Assert.AreEqual(CharacterState.Idle, stateMachine.CurrentState);

            behavior.Handle(new ActivityEvent(ActivityEventType.FocusStarted, 0.3f));
            Assert.AreEqual(CharacterState.FocusCountdown, stateMachine.CurrentState);

            behavior.Handle(new ActivityEvent(ActivityEventType.FocusCompleted, 0.4f));
            Assert.AreEqual(CharacterState.SessionComplete, stateMachine.CurrentState);
        }

        [Test]
        public void DragEndReturnsCharacterToIdle()
        {
            var stateMachine = new CharacterStateMachine();
            var behavior = new BehaviorEngine(stateMachine);

            behavior.Handle(new ActivityEvent(ActivityEventType.DragStart, 0f));
            behavior.Handle(new ActivityEvent(ActivityEventType.DragEnd, 1f));

            Assert.AreEqual(CharacterState.Idle, stateMachine.CurrentState);
        }

        [Test]
        public void InteractionEndReturnsCharacterToFocusCountdownWhenFocusIsActive()
        {
            var stateMachine = new CharacterStateMachine();
            var behavior = new BehaviorEngine(stateMachine, () => true);

            behavior.Handle(new ActivityEvent(ActivityEventType.DragStart, 0f));
            behavior.Handle(new ActivityEvent(ActivityEventType.DragEnd, 1f));

            Assert.AreEqual(CharacterState.FocusCountdown, stateMachine.CurrentState);

            behavior.Handle(new ActivityEvent(ActivityEventType.MouseClick, 2f));
            behavior.Handle(new ActivityEvent(ActivityEventType.MouseClickEnd, 2.6f));

            Assert.AreEqual(CharacterState.FocusCountdown, stateMachine.CurrentState);
        }
    }
}
