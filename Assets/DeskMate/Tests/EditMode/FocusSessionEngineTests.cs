using NUnit.Framework;
using DeskMate;

namespace DeskMate.Tests
{
    public sealed class FocusSessionEngineTests
    {
        [Test]
        public void StartSessionSetsRemainingTimeAndRaisesStart()
        {
            var engine = new FocusSessionEngine();
            var started = false;

            engine.Started += _ => started = true;
            engine.StartSession(90f);

            Assert.IsTrue(started);
            Assert.AreEqual(FocusSessionState.Running, engine.State);
            Assert.AreEqual(90f, engine.RemainingSeconds);
        }

        [Test]
        public void TickCompletesSessionAtZeroAndRaisesCompletedOnce()
        {
            var engine = new FocusSessionEngine();
            var completedCount = 0;
            engine.Completed += _ => completedCount++;

            engine.StartSession(2f);
            engine.Tick(0.75f);
            engine.Tick(1.25f);
            engine.Tick(1f);

            Assert.AreEqual(FocusSessionState.Completed, engine.State);
            Assert.AreEqual(0f, engine.RemainingSeconds);
            Assert.AreEqual(1, completedCount);
        }
    }
}
