using System;
using BlendIn.Core;

namespace BlendIn.Gameplay
{
    /// <summary>
    /// Contract for the player-facing IDENTIFY system: per-player cooldowns,
    /// attempt resolution and elimination routing into <see cref="IMatchService"/>.
    /// </summary>
    public interface IIdentificationService : IService
    {
        /// <summary>Attempts to identify the target character as a real player or NPC.</summary>
        IdentificationResult Attempt(
            int playerId,
            int targetCharacterId,
            bool targetIsRealPlayer,
            IdentificationConfig config);

        /// <summary>Seconds until <paramref name="playerId"/> may attempt IDENTIFY again (0 = ready).</summary>
        float CooldownRemaining(int playerId);

        /// <summary>Seconds of lockout left after repeated wrong attempts (0 = not locked).</summary>
        float LockoutRemaining(int playerId);

        /// <summary>Clears all per-round identification state.</summary>
        void Reset();
    }

    /// <summary>
    /// Local IDENTIFY implementation. Phase 1 resolves attempts against simulated
    /// opponents; Phase 3 puts this exact logic behind server authority — clients
    /// only send the attempt request (spec section 32).
    /// </summary>
    public sealed class IdentificationService : IIdentificationService, ITickableService, IResettableService
    {
        private readonly IEventBus _events;
        private readonly System.Collections.Generic.Dictionary<int, PlayerIdentifyState> _states =
            new System.Collections.Generic.Dictionary<int, PlayerIdentifyState>();

        /// <summary>Creates the service; round results are published on the bus.</summary>
        public IdentificationService(IEventBus events)
        {
            _events = events ?? throw new ArgumentNullException(nameof(events));
        }

        /// <inheritdoc />
        public string Name => nameof(IdentificationService);

        /// <inheritdoc />
        public float CooldownRemaining(int playerId) => State(playerId).CooldownRemaining;

        /// <inheritdoc />
        public float LockoutRemaining(int playerId) => State(playerId).LockoutRemaining;

        /// <inheritdoc />
        public IdentificationResult Attempt(
            int playerId,
            int targetCharacterId,
            bool targetIsRealPlayer,
            IdentificationConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            PlayerIdentifyState state = State(playerId);
            IdentificationResult result = IdentificationResolver.Resolve(
                new IdentificationAttempt(
                    targetIsRealPlayer,
                    state.CooldownRemaining,
                    state.LockoutRemaining,
                    state.ConsecutiveWrongAttempts),
                config);

            switch (result.Outcome)
            {
                case IdentificationOutcome.Correct:
                    state.ConsecutiveWrongAttempts = 0;
                    state.CooldownRemaining = result.NewCooldownSeconds;
                    _events.Publish(new PlayerIdentifiedMessage(playerId, targetCharacterId, correct: true));
                    break;
                case IdentificationOutcome.Wrong:
                    state.ConsecutiveWrongAttempts++;
                    state.CooldownRemaining = result.NewCooldownSeconds;
                    if (result.LockoutTriggered)
                        state.LockoutRemaining = result.LockoutRemainingSeconds;
                    _events.Publish(new PlayerIdentifiedMessage(playerId, targetCharacterId, correct: false));
                    break;
                case IdentificationOutcome.Rejected:
                    // No state change; the caller shows the ability is unavailable.
                    break;
            }

            return result;
        }

        /// <inheritdoc />
        public void Tick(float deltaTime)
        {
            foreach (PlayerIdentifyState state in _states.Values)
            {
                if (state.CooldownRemaining > 0f)
                    state.CooldownRemaining = Math.Max(0f, state.CooldownRemaining - deltaTime);
                if (state.LockoutRemaining > 0f)
                    state.LockoutRemaining = Math.Max(0f, state.LockoutRemaining - deltaTime);
            }
        }

        /// <inheritdoc />
        public void Reset()
        {
            _states.Clear();
        }

        private PlayerIdentifyState State(int playerId)
        {
            if (!_states.TryGetValue(playerId, out PlayerIdentifyState state))
            {
                state = new PlayerIdentifyState();
                _states[playerId] = state;
            }
            return state;
        }

        private sealed class PlayerIdentifyState
        {
            public float CooldownRemaining;
            public float LockoutRemaining;
            public int ConsecutiveWrongAttempts;
        }
    }

    /// <summary>Published after every resolved IDENTIFY attempt.</summary>
    public struct PlayerIdentifiedMessage
    {
        public PlayerIdentifiedMessage(int playerId, int targetCharacterId, bool correct)
        {
            PlayerId = playerId;
            TargetCharacterId = targetCharacterId;
            Correct = correct;
        }

        public int PlayerId { get; }
        public int TargetCharacterId { get; }
        public bool Correct { get; }
    }
}
