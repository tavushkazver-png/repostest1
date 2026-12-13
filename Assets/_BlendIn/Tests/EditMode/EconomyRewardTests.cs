using BlendIn.Economy;
using NUnit.Framework;
using UnityEngine;

namespace BlendIn.Tests.EditMode
{
    /// <summary>Reward table and wallet math (spec sections 24, 30).</summary>
    public sealed class EconomyRewardTests
    {
        private EconomyConfig _config;

        [SetUp]
        public void SetUp() => _config = ScriptableObject.CreateInstance<EconomyConfig>();

        [TearDown]
        public void TearDown()
        {
            if (_config != null)
                Object.DestroyImmediate(_config);
        }

        [Test]
        public void PlainCompletion_PaysCompletionOnly()
        {
            RewardPayout payout = RewardTable.Compute(
                new MatchOutcome(won: false, survived: false, missionsCompleted: 0, correctIdentifications: 0),
                _config);

            Assert.AreEqual(_config.CoinsPerMatchCompleted, payout.Coins);
            Assert.AreEqual(_config.XpPerMatchCompleted, payout.Xp);
        }

        [Test]
        public void MissionsAndIdentifications_LinearlyIncreasePayout()
        {
            RewardPayout single = RewardTable.Compute(
                new MatchOutcome(false, false, 1, 0), _config);
            RewardPayout triple = RewardTable.Compute(
                new MatchOutcome(false, false, 3, 0), _config);

            Assert.AreEqual(single.Coins + 2 * _config.CoinsPerMission, triple.Coins);
        }

        [Test]
        public void Win_AndSurvival_AddTheirBonuses()
        {
            RewardPayout basePayout = RewardTable.Compute(
                new MatchOutcome(false, false, 0, 0), _config);
            RewardPayout winPayout = RewardTable.Compute(
                new MatchOutcome(true, false, 0, 0), _config);
            RewardPayout survivorPayout = RewardTable.Compute(
                new MatchOutcome(false, true, 0, 0), _config);

            Assert.AreEqual(basePayout.Coins + _config.CoinsPerWin, winPayout.Coins);
            Assert.AreEqual(basePayout.Xp + _config.XpPerSurvivedMatch, survivorPayout.Xp);
        }

        [Test]
        public void NullConfig_Throws()
        {
            Assert.Throws<System.ArgumentNullException>(() =>
                RewardTable.Compute(new MatchOutcome(false, false, 0, 0), null));
        }
    }
}
