using BlendIn.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace BlendIn.Tests.EditMode
{
    /// <summary>IDENTIFY rules (spec section 7): correct/wrong/cooldown/lockout.</summary>
    public sealed class IdentificationResolverTests
    {
        private IdentificationConfig _config;

        [SetUp]
        public void SetUp() => _config = ScriptableObject.CreateInstance<IdentificationConfig>();

        [TearDown]
        public void TearDown()
        {
            if (_config != null)
                Object.DestroyImmediate(_config);
        }

        private IdentificationAttempt ReadyAttempt(bool targetIsPlayer, int consecutiveWrong = 0) =>
            new IdentificationAttempt(targetIsPlayer, 0f, 0f, consecutiveWrong);

        [Test]
        public void CorrectAttempt_AwardsPoints_AndStartsCooldown()
        {
            IdentificationResult result = IdentificationResolver.Resolve(
                ReadyAttempt(targetIsPlayer: true), _config);

            Assert.AreEqual(IdentificationOutcome.Correct, result.Outcome);
            Assert.AreEqual(_config.CorrectIdentifyPoints, result.ScoreDelta);
            Assert.AreEqual(_config.CorrectCooldownSeconds, result.NewCooldownSeconds);
            Assert.IsFalse(result.LockoutTriggered);
        }

        [Test]
        public void WrongAttempt_Penalizes_AndStartsLongerCooldown()
        {
            IdentificationResult result = IdentificationResolver.Resolve(
                ReadyAttempt(targetIsPlayer: false), _config);

            Assert.AreEqual(IdentificationOutcome.Wrong, result.Outcome);
            Assert.AreEqual(-_config.WrongIdentifyPenalty, result.ScoreDelta);
            Assert.AreEqual(_config.WrongCooldownSeconds, result.NewCooldownSeconds);
            Assert.Greater(result.NewCooldownSeconds, _config.CorrectCooldownSeconds);
        }

        [Test]
        public void RepeatedWrongAttempts_TriggerLockout()
        {
            IdentificationResult result = IdentificationResolver.Resolve(
                ReadyAttempt(targetIsPlayer: false, consecutiveWrong: _config.WrongAttemptsBeforeLockout - 1),
                _config);

            Assert.IsTrue(result.LockoutTriggered);
            Assert.AreEqual(_config.LockoutSeconds, result.LockoutRemainingSeconds);
        }

        [Test]
        public void AttemptDuringCooldown_IsRejected_WithoutScoreChange()
        {
            IdentificationResult result = IdentificationResolver.Resolve(
                new IdentificationAttempt(true, cooldownRemainingSeconds: 5f, 0f, 0),
                _config);

            Assert.AreEqual(IdentificationOutcome.Rejected, result.Outcome);
            Assert.AreEqual(0, result.ScoreDelta);
        }

        [Test]
        public void AttemptDuringLockout_IsRejected_AndKeepsLockout()
        {
            IdentificationResult result = IdentificationResolver.Resolve(
                new IdentificationAttempt(true, 0f, lockoutRemainingSeconds: 10f, 0),
                _config);

            Assert.AreEqual(IdentificationOutcome.Rejected, result.Outcome);
            Assert.AreEqual(10f, result.LockoutRemainingSeconds);
        }

        [Test]
        public void Service_AppliesResolverResults_OverTime()
        {
            var events = new BlendIn.Core.EventBus();
            var service = new IdentificationService(events);

            IdentificationResult first = service.Attempt(1, 100, targetIsRealPlayer: false, _config);
            Assert.AreEqual(IdentificationOutcome.Wrong, first.Outcome);
            Assert.Greater(service.CooldownRemaining(1), 0f);

            // Tick past the cooldown: ready again.
            service.Tick(first.NewCooldownSeconds + 0.1f);
            Assert.AreEqual(0f, service.CooldownRemaining(1));

            // Third consecutive wrong attempt triggers the lockout.
            service.Attempt(1, 100, targetIsRealPlayer: false, _config);
            IdentificationResult third = service.Attempt(1, 100, targetIsRealPlayer: false, _config);
            Assert.IsTrue(third.LockoutTriggered);
            Assert.Greater(service.LockoutRemaining(1), 0f);

            // While locked, attempts are rejected even after cooldown expires.
            service.Tick(third.NewCooldownSeconds + 0.1f);
            IdentificationResult locked = service.Attempt(1, 100, targetIsRealPlayer: true, _config);
            Assert.AreEqual(IdentificationOutcome.Rejected, locked.Outcome);
        }
    }
}
