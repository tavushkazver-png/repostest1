namespace BlendIn.Gameplay
{
    /// <summary>Outcome of one IDENTIFY attempt against a nearby character.</summary>
    public enum IdentificationOutcome
    {
        /// <summary>Target was a real player: eliminated, points awarded.</summary>
        Correct = 0,
        /// <summary>Target was an NPC: score penalty, cooldown increased.</summary>
        Wrong = 1,
        /// <summary>Attempt rejected because IDENTIFY is cooling down or locked.</summary>
        Rejected = 2
    }

    /// <summary>Full result of one IDENTIFY attempt — what the round systems consume.</summary>
    public readonly struct IdentificationResult
    {
        public IdentificationResult(
            IdentificationOutcome outcome,
            int scoreDelta,
            float newCooldownSeconds,
            bool lockoutTriggered,
            float lockoutRemainingSeconds)
        {
            Outcome = outcome;
            ScoreDelta = scoreDelta;
            NewCooldownSeconds = newCooldownSeconds;
            LockoutTriggered = lockoutTriggered;
            LockoutRemainingSeconds = lockoutRemainingSeconds;
        }

        public IdentificationOutcome Outcome { get; }
        public int ScoreDelta { get; }
        public float NewCooldownSeconds { get; }
        public bool LockoutTriggered { get; }
        public float LockoutRemainingSeconds { get; }
    }

    /// <summary>
    /// Per-attempt state fed into the resolver.
    /// </summary>
    public readonly struct IdentificationAttempt
    {
        public IdentificationAttempt(
            bool isTargetRealPlayer,
            float cooldownRemainingSeconds,
            float lockoutRemainingSeconds,
            int consecutiveWrongAttempts)
        {
            IsTargetRealPlayer = isTargetRealPlayer;
            CooldownRemainingSeconds = cooldownRemainingSeconds;
            LockoutRemainingSeconds = lockoutRemainingSeconds;
            ConsecutiveWrongAttempts = consecutiveWrongAttempts;
        }

        public bool IsTargetRealPlayer { get; }
        public float CooldownRemainingSeconds { get; }
        public float LockoutRemainingSeconds { get; }
        public int ConsecutiveWrongAttempts { get; }
    }

    /// <summary>
    /// Pure IDENTIFY rules (spec section 7). Decides outcome, score delta and the
    /// resulting cooldown/lockout for a single attempt. Unity-free and EditMode-testable;
    /// <see cref="IdentificationService"/> keeps per-player state and calls this.
    /// </summary>
    public static class IdentificationResolver
    {
        /// <summary>Resolves one IDENTIFY attempt against the config.</summary>
        public static IdentificationResult Resolve(
            IdentificationAttempt attempt,
            IdentificationConfig config)
        {
            if (config == null)
                throw new System.ArgumentNullException(nameof(config));

            // Ability locked or still cooling down: the attempt is refused, no score change.
            if (attempt.LockoutRemainingSeconds > 0f)
                return new IdentificationResult(IdentificationOutcome.Rejected, 0, 0f, false, attempt.LockoutRemainingSeconds);
            if (attempt.CooldownRemainingSeconds > 0f)
                return new IdentificationResult(IdentificationOutcome.Rejected, 0, 0f, false, 0f);

            if (attempt.IsTargetRealPlayer)
            {
                return new IdentificationResult(
                    IdentificationOutcome.Correct,
                    config.CorrectIdentifyPoints,
                    config.CorrectCooldownSeconds,
                    lockoutTriggered: false,
                    lockoutRemainingSeconds: 0f);
            }

            int wrongCount = attempt.ConsecutiveWrongAttempts + 1;
            bool lockout = wrongCount >= config.WrongAttemptsBeforeLockout;
            return new IdentificationResult(
                IdentificationOutcome.Wrong,
                -config.WrongIdentifyPenalty,
                config.WrongCooldownSeconds,
                lockout,
                lockout ? config.LockoutSeconds : 0f);
        }
    }
}
