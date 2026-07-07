using NUnit.Framework;
using DeskMate;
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
    }
}
