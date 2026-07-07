using UnityEngine;

namespace DeskMate
{
    public sealed class DesktopNativeBridge : MonoBehaviour, IDesktopNativeBridge
    {
        private readonly KeyboardActivitySampler keyboardActivitySampler = new KeyboardActivitySampler();
        private IDesktopNativeBridge platformBridge;

        public bool IsClickThrough { get; private set; }
        public bool IsAlwaysOnTop { get; private set; }
        public bool IsTransparent { get; private set; }
        public bool IsAutomaticHitTestEnabled { get; private set; }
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
        }

        public void SetTransparentWindow(bool enabled)
        {
            IsTransparent = enabled;
            PlatformBridge.SetTransparentWindow(enabled);
        }

        public void SetAlwaysOnTop(bool enabled)
        {
            IsAlwaysOnTop = enabled;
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
    }
}
