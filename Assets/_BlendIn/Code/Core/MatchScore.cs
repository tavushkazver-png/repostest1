namespace BlendIn.Core
{
    /// <summary>Why a round ended (spec section 7).</summary>
    public enum MatchEndReason
    {
        /// <summary>Round timer expired.</summary>
        TimeExpired = 0,
        /// <summary>Only one active player remains.</summary>
        LastPlayerStanding = 1,
        /// <summary>Host ended the round early (server authority path).</summary>
        EndedByServer = 2
    }

    /// <summary>A single scoring event contributing to a player's total.</summary>
    public readonly struct ScoreEntry
    {
        public ScoreEntry(int playerId, ScoreCategory category, int points)
        {
            PlayerId = playerId;
            Category = category;
            Points = points;
        }

        public int PlayerId { get; }
        public ScoreCategory Category { get; }
        public int Points { get; }
    }

    /// <summary>Scoring categories from spec section 7.</summary>
    public enum ScoreCategory
    {
        /// <summary>Secret mission completed.</summary>
        MissionCompleted = 0,
        /// <summary>Correct IDENTIFY: opponent eliminated.</summary>
        CorrectIdentification = 1,
        /// <summary>Wrong IDENTIFY: negative points.</summary>
        WrongIdentification = 2,
        /// <summary>Survived until round end.</summary>
        Survival = 3,
        /// <summary>Participation in a random event.</summary>
        EventParticipation = 4,
        /// <summary>Additional objective completed.</summary>
        BonusObjective = 5
    }

    /// <summary>Immutable snapshot of one player's round score.</summary>
    public readonly struct PlayerScore
    {
        public PlayerScore(int playerId, int total, int correctIdentifications, int wrongIdentifications, int missionsCompleted)
        {
            PlayerId = playerId;
            Total = total;
            CorrectIdentifications = correctIdentifications;
            WrongIdentifications = wrongIdentifications;
            MissionsCompleted = missionsCompleted;
        }

        public int PlayerId { get; }
        public int Total { get; }
        public int CorrectIdentifications { get; }
        public int WrongIdentifications { get; }
        public int MissionsCompleted { get; }
    }
}
