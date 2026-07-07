using NUnit.Framework;
using DeskMate;

namespace DeskMate.Tests
{
    public sealed class KeyboardActivitySamplerTests
    {
        [Test]
        public void RecordsOnlyRhythmStats()
        {
            var sampler = new KeyboardActivitySampler();

            sampler.RecordKeyDown(1f);
            sampler.RecordKeyDown(1.5f);
            DesktopInputStats stats = sampler.ApplyTo(new DesktopInputStats(), 2f);

            Assert.IsTrue(stats.IsTyping);
            Assert.Greater(stats.TypingSpeed, 0f);
            Assert.AreEqual(0f, stats.MouseX);
            Assert.AreEqual(0f, stats.MouseY);
        }

        [Test]
        public void TypingExpiresAfterQuietWindow()
        {
            var sampler = new KeyboardActivitySampler();
            sampler.RecordKeyDown(1f);

            DesktopInputStats stats = sampler.ApplyTo(new DesktopInputStats(), 4f);

            Assert.IsFalse(stats.IsTyping);
            Assert.AreEqual(0f, stats.TypingSpeed);
        }
    }
}
