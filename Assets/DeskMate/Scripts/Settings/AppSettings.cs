using System;

namespace DeskMate
{
    [Serializable]
    public sealed class AppSettings
    {
        public string characterMode = "colleague";
        public string activityLevel = "standard";
        public bool soundEnabled = true;
        public float volume = 0.5f;
        public int focusDurationMinutes = 25;
        public bool showBubbleText = true;
        public bool alwaysOnTop = true;
        public bool clickThroughEnabled;
        public bool automaticHitTestEnabled = true;
        public string hitTestMode = "raycast";

        public static AppSettings CreateDefault()
        {
            return new AppSettings();
        }

        public void Normalize()
        {
            if (characterMode != "classmate" && characterMode != "colleague")
            {
                characterMode = "colleague";
            }

            if (activityLevel != "quiet" && activityLevel != "standard" && activityLevel != "active")
            {
                activityLevel = "standard";
            }

            if (hitTestMode != "none" && hitTestMode != "opacity" && hitTestMode != "raycast")
            {
                hitTestMode = "raycast";
            }

            volume = Math.Max(0f, Math.Min(1f, volume));
            focusDurationMinutes = Math.Max(1, focusDurationMinutes);
        }

        public DesktopHitTestMode GetDesktopHitTestMode()
        {
            switch (hitTestMode)
            {
                case "none":
                    return DesktopHitTestMode.None;
                case "raycast":
                    return DesktopHitTestMode.Raycast;
                case "opacity":
                    return DesktopHitTestMode.Opacity;
                default:
                    return DesktopHitTestMode.Raycast;
            }
        }
    }
}
