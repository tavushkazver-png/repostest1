namespace BlendIn.Economy
{
    /// <summary>
    /// Pure XP → level mathematics (spec section 24). Quadratic curve:
    /// total XP required to reach level L grows as base·(L−1)², so early levels
    /// arrive quickly and the pace tapers — horizontal, non pay-to-win progression.
    /// No Unity APIs; fully EditMode-testable.
    /// </summary>
    public static class LevelCurve
    {
        /// <summary>Total XP needed to go from level 1 to level 2.</summary>
        public const int BaseXpPerLevel = 1000;

        /// <summary>Highest representable level; beyond this XP keeps accumulating.</summary>
        public const int MaxLevel = 100;

        /// <summary>Total XP required to reach <paramref name="level"/> from level 1.</summary>
        public static long XpRequiredForLevel(int level)
        {
            if (level < 1)
                throw new System.ArgumentOutOfRangeException(nameof(level), "Level starts at 1.");
            if (level > MaxLevel)
                level = MaxLevel;
            return BaseXpPerLevel * (long)(level - 1) * (level - 1);
        }

        /// <summary>Level reached with <paramref name="totalXp"/> accumulated XP (≥ 1).</summary>
        public static int LevelFromTotalXp(long totalXp)
        {
            if (totalXp < 0)
                throw new System.ArgumentOutOfRangeException(nameof(totalXp), "XP cannot be negative.");

            int level = 1;
            while (level < MaxLevel && totalXp >= XpRequiredForLevel(level + 1))
                level++;
            return level;
        }

        /// <summary>XP already accumulated inside the current level (progress bar value).</summary>
        public static long XpIntoLevel(long totalXp)
        {
            int level = LevelFromTotalXp(totalXp);
            if (level >= MaxLevel)
                return totalXp - XpRequiredForLevel(MaxLevel);
            return totalXp - XpRequiredForLevel(level);
        }

        /// <summary>XP still needed to reach the next level; 0 at max level.</summary>
        public static long XpToNextLevel(long totalXp)
        {
            int level = LevelFromTotalXp(totalXp);
            if (level >= MaxLevel)
                return 0;
            return XpRequiredForLevel(level + 1) - totalXp;
        }

        /// <summary>True when crossing from <paramref name="oldTotalXp"/> to <paramref name="newTotalXp"/> reaches a new level.</summary>
        public static bool LevelUpOccurred(long oldTotalXp, long newTotalXp) =>
            LevelFromTotalXp(newTotalXp) > LevelFromTotalXp(oldTotalXp);
    }
}
