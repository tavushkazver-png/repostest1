namespace BlendIn.Economy
{
    /// <summary>A single currency/XP payout, computed from match outcome.</summary>
    public readonly struct RewardPayout
    {
        public RewardPayout(long coins, long xp)
        {
            Coins = coins;
            Xp = xp;
        }

        public long Coins { get; }
        public long Xp { get; }

        public static RewardPayout Empty => new RewardPayout(0, 0);
    }

    /// <summary>Inputs describing how a match went, used to compute rewards.</summary>
    public readonly struct MatchOutcome
    {
        public MatchOutcome(bool won, bool survived, int missionsCompleted, int correctIdentifications)
        {
            Won = won;
            Survived = survived;
            MissionsCompleted = missionsCompleted;
            CorrectIdentifications = correctIdentifications;
        }

        public bool Won { get; }
        public bool Survived { get; }
        public int MissionsCompleted { get; }
        public int CorrectIdentifications { get; }
    }

    /// <summary>
    /// Pure reward table: outcome in, payout out (spec section 24 reward sources).
    /// Unity-free so the numbers are unit-testable and tunable in isolation.
    /// </summary>
    public static class RewardTable
    {
        /// <summary>Computes the total payout for a finished match.</summary>
        public static RewardPayout Compute(MatchOutcome outcome, EconomyConfig config)
        {
            if (config == null)
                throw new System.ArgumentNullException(nameof(config));

            long coins = config.CoinsPerMatchCompleted
                         + (long)outcome.MissionsCompleted * config.CoinsPerMission
                         + (long)outcome.CorrectIdentifications * config.CoinsPerCorrectIdentification;
            long xp = config.XpPerMatchCompleted
                      + (long)outcome.MissionsCompleted * config.XpPerMission
                      + (long)outcome.CorrectIdentifications * config.XpPerCorrectIdentification;

            if (outcome.Won)
            {
                coins += config.CoinsPerWin;
                xp += config.XpPerWin;
            }
            if (outcome.Survived)
                xp += config.XpPerSurvivedMatch;

            return new RewardPayout(coins, xp);
        }
    }
}
