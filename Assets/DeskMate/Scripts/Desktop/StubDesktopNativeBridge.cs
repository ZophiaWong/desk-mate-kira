using UnityEngine;
using UnityEngine.InputSystem;

namespace DeskMate
{
    public sealed class StubDesktopNativeBridge : IDesktopNativeBridge
    {
        private bool clickThrough;
        private bool alwaysOnTop;
        private bool transparent;
        private bool automaticHitTest;
        private bool fitToMonitor;
        private int monitorToFit;
        private DesktopHitTestMode hitTestMode = DesktopHitTestMode.Opacity;

        public void SetTransparentWindow(bool enabled)
        {
            transparent = enabled;
        }

        public void SetAlwaysOnTop(bool enabled)
        {
            alwaysOnTop = enabled;
        }

        public void SetClickThrough(bool enabled)
        {
            clickThrough = enabled;
        }

        public void SetAutomaticHitTest(bool enabled, DesktopHitTestMode mode)
        {
            automaticHitTest = enabled;
            hitTestMode = mode;
        }

        public void SetFitToMonitor(bool enabled, int monitorIndex)
        {
            fitToMonitor = enabled;
            monitorToFit = Mathf.Max(0, monitorIndex);
        }

        public void StartDrag()
        {
        }

        public void EndDrag()
        {
        }

        public DesktopInputStats GetInputStats()
        {
            Vector2 mousePosition = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
            return new DesktopInputStats
            {
                MouseX = mousePosition.x,
                MouseY = mousePosition.y,
                IdleSeconds = 0f
            };
        }

        public override string ToString()
        {
            return $"StubDesktopNativeBridge(transparent={transparent}, alwaysOnTop={alwaysOnTop}, clickThrough={clickThrough}, automaticHitTest={automaticHitTest}, hitTestMode={hitTestMode}, fitToMonitor={fitToMonitor}, monitorToFit={monitorToFit})";
        }
    }
}
