using NUnit.Framework;
using DeskMate;

namespace DeskMate.Tests
{
    public sealed class SettingsManagerTests
    {
        [Test]
        public void DefaultSettingsMatchPocDefaults()
        {
            AppSettings settings = AppSettings.CreateDefault();

            Assert.AreEqual("colleague", settings.characterMode);
            Assert.AreEqual("standard", settings.activityLevel);
            Assert.IsTrue(settings.soundEnabled);
            Assert.AreEqual(0.5f, settings.volume);
            Assert.AreEqual(25, settings.focusDurationMinutes);
            Assert.IsTrue(settings.showBubbleText);
            Assert.IsTrue(settings.alwaysOnTop);
            Assert.IsFalse(settings.clickThroughEnabled);
            Assert.IsTrue(settings.automaticHitTestEnabled);
            Assert.AreEqual("raycast", settings.hitTestMode);
        }

        [Test]
        public void NormalizeClampsUnsafeValues()
        {
            var settings = new AppSettings
            {
                characterMode = "invalid",
                activityLevel = "loud",
                hitTestMode = "window-message",
                volume = 2f,
                focusDurationMinutes = -4
            };

            settings.Normalize();

            Assert.AreEqual("colleague", settings.characterMode);
            Assert.AreEqual("standard", settings.activityLevel);
            Assert.AreEqual("raycast", settings.hitTestMode);
            Assert.AreEqual(1f, settings.volume);
            Assert.AreEqual(1, settings.focusDurationMinutes);
        }
    }
}
