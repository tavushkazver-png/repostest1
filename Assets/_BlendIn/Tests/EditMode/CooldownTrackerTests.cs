using BlendIn.Abilities;
using NUnit.Framework;

namespace BlendIn.Tests.EditMode
{
    /// <summary>Ability cooldown bookkeeping (spec section 23).</summary>
    public sealed class CooldownTrackerTests
    {
        [Test]
        public void NewTracker_IsReady()
        {
            var tracker = new CooldownTracker();
            Assert.IsTrue(tracker.IsReady("mimic"));
            Assert.AreEqual(0f, tracker.Remaining("mimic"));
        }

        [Test]
        public void Start_ThenTick_DecreasesRemaining()
        {
            var tracker = new CooldownTracker();
            tracker.Start("mimic", 10f);

            tracker.Tick(3f);
            Assert.AreEqual(7f, tracker.Remaining("mimic"), 0.001f);
            Assert.IsFalse(tracker.IsReady("mimic"));

            tracker.Tick(7f);
            Assert.AreEqual(0f, tracker.Remaining("mimic"));
            Assert.IsTrue(tracker.IsReady("mimic"));
        }

        [Test]
        public void Tick_DoesNotGoNegative()
        {
            var tracker = new CooldownTracker();
            tracker.Start("mimic", 5f);
            tracker.Tick(100f);
            Assert.AreEqual(0f, tracker.Remaining("mimic"));
        }

        [Test]
        public void Cooldowns_ExpireIndependently()
        {
            var tracker = new CooldownTracker();
            tracker.Start("mimic", 5f);
            tracker.Start("decoy", 20f);

            tracker.Tick(10f);
            Assert.IsTrue(tracker.IsReady("mimic"));
            Assert.AreEqual(10f, tracker.Remaining("decoy"), 0.001f);
        }

        [Test]
        public void Clear_RemovesCooldownImmediately()
        {
            var tracker = new CooldownTracker();
            tracker.Start("mimic", 30f);
            tracker.Clear("mimic");
            Assert.IsTrue(tracker.IsReady("mimic"));
        }

        [Test]
        public void NegativeDuration_Throws()
        {
            var tracker = new CooldownTracker();
            Assert.Throws<System.ArgumentOutOfRangeException>(() => tracker.Start("mimic", -1f));
        }
    }
}
