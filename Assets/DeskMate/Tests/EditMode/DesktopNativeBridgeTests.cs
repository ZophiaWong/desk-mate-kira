using NUnit.Framework;
using DeskMate;
using System.Reflection;
using UnityEngine;

namespace DeskMate.Tests
{
    public sealed class DesktopNativeBridgeTests
    {
        [Test]
        public void AutomaticHitTestStateIsTrackedSeparatelyFromManualClickThrough()
        {
            var bridgeObject = new GameObject("Desktop Native Bridge Test");
            try
            {
                var bridge = bridgeObject.AddComponent<DesktopNativeBridge>();

                bridge.SetClickThrough(false);
                bridge.SetAutomaticHitTest(true, DesktopHitTestMode.Opacity);

                Assert.IsFalse(bridge.IsClickThrough);
                Assert.IsTrue(bridge.IsAutomaticHitTestEnabled);
                Assert.AreEqual(DesktopHitTestMode.Opacity, bridge.HitTestMode);
            }
            finally
            {
                Object.DestroyImmediate(bridgeObject);
            }
        }

        [Test]
        public void FitToMonitorStateIsTrackedForDesktopWindowSizing()
        {
            var bridgeObject = new GameObject("Desktop Native Bridge Fit Test");
            try
            {
                var bridge = bridgeObject.AddComponent<DesktopNativeBridge>();

                bridge.SetFitToMonitor(true, 0);

                Assert.IsTrue(bridge.IsFitToMonitorEnabled);
                Assert.AreEqual(0, bridge.MonitorToFit);

                bridge.SetFitToMonitor(false, 2);

                Assert.IsFalse(bridge.IsFitToMonitorEnabled);
                Assert.AreEqual(2, bridge.MonitorToFit);
            }
            finally
            {
                Object.DestroyImmediate(bridgeObject);
            }
        }

        [Test]
        public void AlwaysOnTopIsReappliedAcrossStartupFrames()
        {
            var bridgeObject = new GameObject("Desktop Native Bridge Topmost Test");
            try
            {
                var bridge = bridgeObject.AddComponent<DesktopNativeBridge>();
                var recordingBridge = new RecordingDesktopNativeBridge();
                SetPlatformBridge(bridge, recordingBridge);

                bridge.SetAlwaysOnTop(true);
                InvokeUpdate(bridge);
                InvokeUpdate(bridge);

                Assert.GreaterOrEqual(recordingBridge.AlwaysOnTopCalls, 3);
                Assert.IsTrue(recordingBridge.LastAlwaysOnTop);
            }
            finally
            {
                Object.DestroyImmediate(bridgeObject);
            }
        }

        private static void SetPlatformBridge(DesktopNativeBridge bridge, IDesktopNativeBridge platformBridge)
        {
            typeof(DesktopNativeBridge)
                .GetField("platformBridge", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(bridge, platformBridge);
        }

        private static void InvokeUpdate(DesktopNativeBridge bridge)
        {
            typeof(DesktopNativeBridge)
                .GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(bridge, null);
        }

        private sealed class RecordingDesktopNativeBridge : IDesktopNativeBridge
        {
            public int AlwaysOnTopCalls { get; private set; }
            public bool LastAlwaysOnTop { get; private set; }

            public void SetTransparentWindow(bool enabled)
            {
            }

            public void SetAlwaysOnTop(bool enabled)
            {
                AlwaysOnTopCalls++;
                LastAlwaysOnTop = enabled;
            }

            public void SetClickThrough(bool enabled)
            {
            }

            public void SetAutomaticHitTest(bool enabled, DesktopHitTestMode mode)
            {
            }

            public void SetFitToMonitor(bool enabled, int monitorIndex)
            {
            }

            public void StartDrag()
            {
            }

            public void EndDrag()
            {
            }

            public DesktopInputStats GetInputStats()
            {
                return default;
            }
        }
    }
}
