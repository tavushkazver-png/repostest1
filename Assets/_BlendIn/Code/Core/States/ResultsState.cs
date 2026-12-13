namespace BlendIn.Core.States
{
    /// <summary>
    /// Animated results screen and reward payout (spec section 30). Reads final
    /// scores from MatchService, asks EconomyService to grant Coins/XP, then
    /// returns to MainMenu (Play Again → Lobby).
    /// </summary>
    public sealed class ResultsState : IGameState
    {
        /// <inheritdoc />
        public GameStateId Id => GameStateId.Results;

        /// <inheritdoc />
        public void Enter(GameContext context)
        {
            // Phase 6 wires the animated awards UI; Phase 7 adds level-up and
            // achievement popups driven from the payout below.
        }

        /// <inheritdoc />
        public void Tick(GameContext context, float deltaTime)
        {
        }

        /// <inheritdoc />
        public void Exit(GameContext context)
        {
        }
    }
}
