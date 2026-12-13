using BlendIn.Core;
using NUnit.Framework;
using UnityEngine;

namespace BlendIn.Tests.EditMode
{
    /// <summary>Match rule validation (spec section 7).</summary>
    public sealed class MatchRulesTests
    {
        [Test]
        public void PlayerCount_Bounds_AreEnforced()
        {
            Assert.IsFalse(MatchRules.ValidatePlayerCount(1).IsValid);
            Assert.IsTrue(MatchRules.ValidatePlayerCount(2).IsValid);
            Assert.IsTrue(MatchRules.ValidatePlayerCount(12).IsValid);
            Assert.IsFalse(MatchRules.ValidatePlayerCount(17).IsValid);
        }

        [Test]
        public void Duration_Bounds_AreEnforced()
        {
            Assert.IsFalse(MatchRules.ValidateDuration(6f * 60f - 1f).IsValid);
            Assert.IsTrue(MatchRules.ValidateDuration(6f * 60f).IsValid);
            Assert.IsTrue(MatchRules.ValidateDuration(8f * 60f).IsValid);
            Assert.IsFalse(MatchRules.ValidateDuration(8f * 60f + 1f).IsValid);
        }

        [Test]
        public void NpcCount_Bounds_AreEnforced()
        {
            Assert.IsFalse(MatchRules.ValidateNpcCount(59).IsValid);
            Assert.IsTrue(MatchRules.ValidateNpcCount(60).IsValid);
            Assert.IsTrue(MatchRules.ValidateNpcCount(150).IsValid);
            Assert.IsFalse(MatchRules.ValidateNpcCount(151).IsValid);
        }

        [Test]
        public void Validate_ReportsFirstFailingRule()
        {
            MatchRules.ValidationReport report = MatchRules.Validate(1, 60f, 100);
            Assert.IsFalse(report.IsValid);
            StringAssert.Contains("players", report.Reason);
        }

        [Test]
        public void MatchConfig_ValidatesItsSerializedValues()
        {
            MatchConfig config = ScriptableObject.CreateInstance<MatchConfig>();
            try
            {
                Assert.IsTrue(config.Validate().IsValid);
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }

        [Test]
        public void MatchService_RejectsInvalidConfig()
        {
            var events = new EventBus();
            var service = new MatchService(events);
            MatchConfig invalid = ScriptableObject.CreateInstance<MatchConfig>();
            // Force an illegal player count (below the 2-player minimum) via the
            // serialized property, since defaults are legal by design.
            var so = new UnityEditor.SerializedObject(invalid);
            so.FindProperty("_playerCount").intValue = 1;
            so.ApplyModifiedPropertiesWithoutUndo();
            try
            {
                Assert.IsFalse(invalid.Validate().IsValid);
                Assert.Throws<System.InvalidOperationException>(
                    () => service.StartMatch(invalid, new[] { 1, 2, 3 }));
            }
            finally
            {
                Object.DestroyImmediate(invalid);
            }
        }

        [Test]
        public void MatchService_ScoresAndEliminations_FollowRoundRules()
        {
            var events = new EventBus();
            var service = new MatchService(events);
            MatchConfig config = ScriptableObject.CreateInstance<MatchConfig>();
            try
            {
                service.StartMatch(config, new[] { 1, 2, 3 });
                Assert.IsTrue(service.IsMatchRunning);

                service.ApplyScore(new ScoreEntry(1, ScoreCategory.MissionCompleted, 100));
                service.ApplyScore(new ScoreEntry(1, ScoreCategory.CorrectIdentification, 300));
                service.ApplyScore(new ScoreEntry(2, ScoreCategory.WrongIdentification, -50));

                Assert.AreEqual(400, service.GetScores()[0].Total);
                Assert.AreEqual(-50, System.Linq.Enumerable.First(service.GetScores(), s => s.PlayerId == 2).Total);

                // One elimination left → not ended; second elimination → last player standing.
                service.EliminatePlayer(2);
                Assert.IsTrue(service.IsMatchRunning);
                service.EliminatePlayer(3);
                Assert.IsFalse(service.IsMatchRunning);
                Assert.AreEqual(MatchEndReason.LastPlayerStanding, service.LastEndReason);
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }

        [Test]
        public void MatchService_TimerExpiration_EndsRound()
        {
            var events = new EventBus();
            var service = new MatchService(events);
            MatchConfig config = ScriptableObject.CreateInstance<MatchConfig>();
            try
            {
                service.StartMatch(config, new[] { 1, 2 });
                service.Tick(config.DurationSeconds + 1f);
                Assert.IsFalse(service.IsMatchRunning);
                Assert.AreEqual(MatchEndReason.TimeExpired, service.LastEndReason);
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }
    }
}
