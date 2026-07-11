namespace DeskMate
{
    public interface IDesktopNativeBridge
    {
        void SetTransparentWindow(bool enabled);
        void SetAlwaysOnTop(bool enabled);
        void SetClickThrough(bool enabled);
        void SetAutomaticHitTest(bool enabled, DesktopHitTestMode mode);
        void SetFitToMonitor(bool enabled, int monitorIndex);
        void StartDrag();
        void EndDrag();
        DesktopInputStats GetInputStats();
    }
}
