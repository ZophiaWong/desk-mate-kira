using Kirurobo;
using UnityEngine;

namespace DeskMate
{
    public sealed class UniWindowDesktopNativeBridge : IDesktopNativeBridge
    {
        private readonly IDesktopNativeBridge fallbackBridge;

        public UniWindowDesktopNativeBridge(IDesktopNativeBridge fallbackBridge)
        {
            this.fallbackBridge = fallbackBridge;
        }

        public void SetTransparentWindow(bool enabled)
        {
            UniWindowController controller = GetController();
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                controller.currentCamera = mainCamera;
            }

            controller.autoSwitchCameraBackground = true;
            controller.keyColor = new Color32(0x01, 0x00, 0x01, 0x00);
            controller.transparentType = UniWindowController.TransparentType.ColorKey;
            controller.SetTransparentType(UniWindowController.TransparentType.ColorKey);
            controller.isTransparent = enabled;
        }

        public void SetAlwaysOnTop(bool enabled)
        {
            GetController().isTopmost = enabled;
        }

        public void SetClickThrough(bool enabled)
        {
            UniWindowController controller = GetController();
            controller.isHitTestEnabled = false;
            controller.isClickThrough = enabled;
        }

        public void SetAutomaticHitTest(bool enabled, DesktopHitTestMode mode)
        {
            UniWindowController controller = GetController();
            controller.hitTestType = ToUniWindowHitTestType(mode == DesktopHitTestMode.Opacity ? DesktopHitTestMode.Raycast : mode);
            controller.isClickThrough = false;
            controller.isHitTestEnabled = enabled && mode != DesktopHitTestMode.None;
        }

        public void SetFitToMonitor(bool enabled, int monitorIndex)
        {
            UniWindowController controller = GetController();
            controller.monitorToFit = Mathf.Max(0, monitorIndex);
            controller.shouldFitMonitor = enabled;
        }

        public void StartDrag()
        {
            fallbackBridge.StartDrag();
        }

        public void EndDrag()
        {
            fallbackBridge.EndDrag();
        }

        public DesktopInputStats GetInputStats()
        {
            return fallbackBridge.GetInputStats();
        }

        private static UniWindowController GetController()
        {
            UniWindowController controller = UniWindowController.current;
            if (controller != null)
            {
                return controller;
            }

            controller = Object.FindAnyObjectByType<UniWindowController>();
            if (controller != null)
            {
                return controller;
            }

            var controllerObject = new GameObject(nameof(UniWindowController));
            Object.DontDestroyOnLoad(controllerObject);
            return controllerObject.AddComponent<UniWindowController>();
        }

        private static UniWindowController.HitTestType ToUniWindowHitTestType(DesktopHitTestMode mode)
        {
            switch (mode)
            {
                case DesktopHitTestMode.None:
                    return UniWindowController.HitTestType.None;
                case DesktopHitTestMode.Raycast:
                    return UniWindowController.HitTestType.Raycast;
                case DesktopHitTestMode.Opacity:
                default:
                    return UniWindowController.HitTestType.Opacity;
            }
        }
    }
}
