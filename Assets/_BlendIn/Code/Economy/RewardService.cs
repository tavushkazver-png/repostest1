using BlendIn.Core;

namespace BlendIn.Economy
{
    /// <summary>
    /// Thin facade converting raw match results (spec section 30 numbers) into the
    /// <see cref="MatchOutcome"/> the reward table consumes, and granting them via
    /// <see cref="IEconomyService"/>.
    /// </summary>
    public sealed class RewardService : IService
    {
        /// <inheritdoc />
        public string Name => nameof(RewardService);

        /// <summary>Builds the outcome record from results-screen numbers.</summary>
        public MatchOutcome BuildOutcome(bool won, bool survived, int missionsCompleted, int correctIdentifications) =>
            new MatchOutcome(won, survived, missionsCompleted, correctIdentifications);

        /// <summary>Computes (without granting) the payout for preview screens.</summary>
        public RewardPayout Preview(MatchOutcome outcome, EconomyConfig config) =>
            RewardTable.Compute(outcome, config);

        /// <summary>Grants the payout to the player and returns what was granted.</summary>
        public RewardPayout Grant(MatchOutcome outcome, EconomyConfig config, IEconomyService economy)
        {
            RewardPayout payout = RewardTable.Compute(outcome, config);
            economy.AddCoins(payout.Coins);
            economy.AddXp(payout.Xp);
            return payout;
        }
    }
}
