namespace DeskMate
{
    public enum ActivityEventType
    {
        MouseNear,
        MouseHover,
        MouseClick,
        DragStart,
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
