using BlendIn.Economy;
using NUnit.Framework;
using UnityEngine;

namespace BlendIn.Tests.EditMode
{
    /// <summary>Level curve invariants (spec section 24: XP → level).</summary>
    public sealed class LevelCurveTests
    {
        [Test]
        public void Level1_RequiresZeroXp()
        {
            Assert.AreEqual(0, LevelCurve.XpRequiredForLevel(1));
            Assert.AreEqual(1, LevelCurve.LevelFromTotalXp(0));
        }

        [Test]
        public void Level2_RequiresBaseXp()
        {
            Assert.AreEqual(LevelCurve.BaseXpPerLevel, LevelCurve.XpRequiredForLevel(2));
            Assert.AreEqual(2, LevelCurve.LevelFromTotalXp(LevelCurve.BaseXpPerLevel));
        }

        [Test]
        public void Curve_IsMonotonic()
        {
            for (int level = 1; level < LevelCurve.MaxLevel; level++)
                Assert.GreaterOrEqual(
                    LevelCurve.XpRequiredForLevel(level + 1),
                    LevelCurve.XpRequiredForLevel(level),
                    $"XP requirement must not decrease at level {level}.");
        }

        [Test]
        public void LevelUpDetection_WorksAcrossBoundary()
        {
            long boundary = LevelCurve.XpRequiredForLevel(3);
            Assert.IsFalse(LevelCurve.LevelUpOccurred(boundary - 1, boundary - 1));
            Assert.IsTrue(LevelCurve.LevelUpOccurred(boundary - 1, boundary));
        }

        [Test]
        public void XpIntoLevelAndToNext_AreConsistent()
        {
            long totalXp = 2500;
            int level = LevelCurve.LevelFromTotalXp(totalXp);
            Assert.AreEqual(
                LevelCurve.XpRequiredForLevel(level + 1) - LevelCurve.XpRequiredForLevel(level),
                LevelCurve.XpIntoLevel(totalXp) + LevelCurve.XpToNextLevel(totalXp));
        }

        [Test]
        public void NegativeXp_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () => LevelCurve.LevelFromTotalXp(-1));
        }
    }
}
