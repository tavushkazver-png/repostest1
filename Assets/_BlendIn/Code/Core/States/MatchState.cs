namespace BlendIn.Core.States
{
    /// <summary>
    /// Live round. Per-frame work (round timer, cooldowns) runs in the registered
    /// ITickableService instances, driven by GameBootstrap — this state only tracks
    /// the round end to hand its reason to ResultsState (spec section 30).
    /// </summary>
    public sealed class MatchState : IGameState
    {
        /// <summary>Reason the most recent round ended, consumed by ResultsState.</summary>
        public MatchEndReason? LastEndReason => _lastEndReason;

        private MatchEndReason? _lastEndReason;

        /// <inheritdoc />
        public GameStateId Id => GameStateId.Match;

        /// <inheritdoc />
        public void Enter(GameContext context)
        {
            _lastEndReason = null;
            context.Events.Subscribe<MatchEndedMessage>(OnMatchEnded);
        }

        /// <inheritdoc />
        public void Tick(GameContext context, float deltaTime)
        {
        }

        /// <inheritdoc />
        public void Exit(GameContext context)
        {
            context.Events.Unsubscribe<MatchEndedMessage>(OnMatchEnded);
        }

        private void OnMatchEnded(MatchEndedMessage message)
        {
            _lastEndReason = message.Reason;
        }
    }
}
