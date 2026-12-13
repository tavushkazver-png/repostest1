namespace BlendIn.Core
{
    /// <summary>
    /// Pure, data-less match rule constants and validation (spec section 7).
    /// Kept free of Unity APIs so it is unit-testable in EditMode.
    /// </summary>
    public static class MatchRules
    {
        public const int MinPlayers = 2;
        public const int MaxPlayers = 16;
        public const int RecommendedMinPlayers = 6;
        public const int RecommendedMaxPlayers = 12;

        /// <summary>Shortest legal match duration, 6 minutes (spec: 6–8 minutes).</summary>
        public const float MinDurationSeconds = 6f * 60f;
        /// <summary>Longest legal match duration, 8 minutes.</summary>
        public const float MaxDurationSeconds = 8f * 60f;

        public const int MinNpcCount = 60;
        public const int MaxNpcCount = 150;

        /// <summary>Result of validating a proposed match setup.</summary>
        public readonly struct ValidationReport
        {
            public ValidationReport(bool isValid, string reason)
            {
                IsValid = isValid;
                Reason = reason;
            }

            public bool IsValid { get; }
            public string Reason { get; }
        }

        /// <summary>Validates a proposed player count against the legal range.</summary>
        public static ValidationReport ValidatePlayerCount(int playerCount)
        {
            if (playerCount < MinPlayers)
                return new ValidationReport(false, $"Need at least {MinPlayers} players, got {playerCount}.");
            if (playerCount > MaxPlayers)
                return new ValidationReport(false, $"At most {MaxPlayers} players allowed, got {playerCount}.");
            return new ValidationReport(true, string.Empty);
        }

        /// <summary>Validates a proposed match duration in seconds against the legal range.</summary>
        public static ValidationReport ValidateDuration(float durationSeconds)
        {
            if (durationSeconds < MinDurationSeconds)
                return new ValidationReport(false, $"Match too short: {durationSeconds:F0}s, minimum {MinDurationSeconds:F0}s.");
            if (durationSeconds > MaxDurationSeconds)
                return new ValidationReport(false, $"Match too long: {durationSeconds:F0}s, maximum {MaxDurationSeconds:F0}s.");
            return new ValidationReport(true, string.Empty);
        }

        /// <summary>Validates a proposed NPC crowd size against the legal range.</summary>
        public static ValidationReport ValidateNpcCount(int npcCount)
        {
            if (npcCount < MinNpcCount)
                return new ValidationReport(false, $"Need at least {MinNpcCount} NPCs, got {npcCount}.");
            if (npcCount > MaxNpcCount)
                return new ValidationReport(false, $"At most {MaxNpcCount} NPCs allowed, got {npcCount}.");
            return new ValidationReport(true, string.Empty);
        }

        /// <summary>Validates the full setup at once; returns the first failing rule.</summary>
        public static ValidationReport Validate(int playerCount, float durationSeconds, int npcCount)
        {
            ValidationReport report = ValidatePlayerCount(playerCount);
            if (!report.IsValid) return report;
            report = ValidateDuration(durationSeconds);
            if (!report.IsValid) return report;
            return ValidateNpcCount(npcCount);
        }
    }
}
