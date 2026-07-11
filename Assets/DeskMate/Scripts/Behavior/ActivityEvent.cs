namespace DeskMate
{
    public enum ActivityEventType
    {
        MouseNear,
        MouseHover,
        MouseHoverEnd,
        MouseClick,
        MouseClickEnd,
        DragStart,
        Dragging,
        DragEnd,
        TypingStarted,
        TypingBurst,
        FocusStarted,
        FocusCompleted
    }

    public readonly struct ActivityEvent
    {
        public ActivityEvent(ActivityEventType type, float timestamp)
        {
            Type = type;
            Timestamp = timestamp;
        }

        public ActivityEventType Type { get; }
        public float Timestamp { get; }
    }
}
