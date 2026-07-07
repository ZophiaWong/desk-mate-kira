namespace DeskMate
{
    public sealed class ActivityClassifier
    {
        private bool wasTyping;

        public bool TryClassifyTyping(DesktopInputStats stats, float timestamp, out ActivityEvent activityEvent)
        {
            if (stats.IsTyping && !wasTyping)
            {
                wasTyping = true;
                activityEvent = new ActivityEvent(ActivityEventType.TypingStarted, timestamp);
                return true;
            }

            if (stats.IsTyping && stats.TypingSpeed >= 2.5f)
            {
                activityEvent = new ActivityEvent(ActivityEventType.TypingBurst, timestamp);
                return true;
            }

            if (!stats.IsTyping)
            {
                wasTyping = false;
            }

            activityEvent = default;
            return false;
        }

        public static bool IsMouseNear(float mouseX, float mouseY, float centerX, float centerY, float radiusPixels)
        {
            float deltaX = mouseX - centerX;
            float deltaY = mouseY - centerY;
            return (deltaX * deltaX) + (deltaY * deltaY) <= radiusPixels * radiusPixels;
        }
    }
}
