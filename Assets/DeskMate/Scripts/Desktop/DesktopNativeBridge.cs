using System;
using UnityEngine;

namespace DeskMate
{
    public sealed class DesktopNativeBridge : MonoBehaviour, IDesktopNativeBridge
    {
        private const int AlwaysOnTopReapplyFrames = 30;

        private readonly KeyboardActivitySampler keyboardActivitySampler = new KeyboardActivitySampler();
        private IDesktopNativeBridge platformBridge;
        private int alwaysOnTopReapplyFramesRemaining;

        public bool IsClickThrough { get; private set; }
        public bool IsAlwaysOnTop { get; private set; }
        public bool IsTransparent { get; private set; }
        public bool IsAutomaticHitTestEnabled { get; private set; }
        public bool IsFitToMonitorEnabled { get; private set; }
        public int MonitorToFit { get; private set; }
        public DesktopHitTestMode HitTestMode { get; private set; } = DesktopHitTestMode.Opacity;

        private IDesktopNativeBridge PlatformBridge
        {
            get
            {
                if (platformBridge == null)
                {
                    platformBridge = CreatePlatformBridge();
                }

                return platformBridge;
            }
        }

        private void Awake()
        {
            platformBridge = CreatePlatformBridge();
        }

        private void Update()
        {
            keyboardActivitySampler.PollUnityKeyboard(Time.unscaledTime);
            ReapplyAlwaysOnTopIfPending();
        }

        public void SetTransparentWindow(bool enabled)
        {
            IsTransparent = enabled;
            PlatformBridge.SetTransparentWindow(enabled);
        }

        public void SetAlwaysOnTop(bool enabled)
        {
            IsAlwaysOnTop = enabled;
            alwaysOnTopReapplyFramesRemaining = AlwaysOnTopReapplyFrames;
            PlatformBridge.SetAlwaysOnTop(enabled);
        }

        public void SetClickThrough(bool enabled)
        {
            IsClickThrough = enabled;
            PlatformBridge.SetClickThrough(enabled);
        }

        public void SetAutomaticHitTest(bool enabled, DesktopHitTestMode mode)
        {
            IsAutomaticHitTestEnabled = enabled;
            HitTestMode = mode;
            if (enabled && mode != DesktopHitTestMode.None)
            {
                IsClickThrough = false;
            }

            PlatformBridge.SetAutomaticHitTest(enabled, mode);
        }

        public void SetFitToMonitor(bool enabled, int monitorIndex)
        {
            IsFitToMonitorEnabled = enabled;
            MonitorToFit = Math.Max(0, monitorIndex);
            PlatformBridge.SetFitToMonitor(enabled, MonitorToFit);
        }

        public void StartDrag()
        {
            PlatformBridge.StartDrag();
        }

        public void EndDrag()
        {
            PlatformBridge.EndDrag();
        }

        public DesktopInputStats GetInputStats()
        {
            DesktopInputStats stats = PlatformBridge.GetInputStats();
            return keyboardActivitySampler.ApplyTo(stats, Time.unscaledTime);
        }

        private static IDesktopNativeBridge CreatePlatformBridge()
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            return new UniWindowDesktopNativeBridge(new UnityDllImportDesktopNativeBridge());
#else
            return new StubDesktopNativeBridge();
#endif
        }

        private void ReapplyAlwaysOnTopIfPending()
        {
            if (alwaysOnTopReapplyFramesRemaining <= 0)
            {
                return;
            }

            alwaysOnTopReapplyFramesRemaining--;
            PlatformBridge.SetAlwaysOnTop(IsAlwaysOnTop);
        }
    }
}
