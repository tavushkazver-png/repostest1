namespace BlendIn.Data
{
    /// <summary>
    /// Persisted player profile (spec section 34). Plain serializable data —
    /// no behaviour, no Unity object references, JSON-friendly.
    /// </summary>
    [System.Serializable]
    public sealed class PlayerProfileData
    {
        /// <summary>Schema version this instance was written with.</summary>
        public int schemaVersion = SaveSchema.CurrentVersion;

        /// <summary>Display name shown in menus and results.</summary>
        public string playerName = SaveSchema.DefaultPlayerName;

        public long coins = SaveSchema.StartingCoins;
        public long totalXp = 0;

        /// <summary>Ability definition ids the player has unlocked (max 2 active + 1 passive equipped).</summary>
        public System.Collections.Generic.List<string> unlockedAbilityIds =
            new System.Collections.Generic.List<string>();

        /// <summary>Equipped loadout: [0..1] active ability ids, [2] passive ability id.</summary>
        public System.Collections.Generic.List<string> equippedAbilityIds =
            new System.Collections.Generic.List<string>();

        /// <summary>Owned upgrade node ids with their purchased level, keyed by node id.</summary>
        public System.Collections.Generic.List<UpgradeProgressData> upgrades =
            new System.Collections.Generic.List<UpgradeProgressData>();

        /// <summary>Cumulative career statistics feeding results-screen nominations.</summary>
        public CareerStatsData stats = new CareerStatsData();
    }

    /// <summary>Per-upgrade purchased level in the save file.</summary>
    [System.Serializable]
    public sealed class UpgradeProgressData
    {
        public string upgradeId = string.Empty;
        public int level = 0;
    }

    /// <summary>Cumulative statistics across all matches.</summary>
    [System.Serializable]
    public sealed class CareerStatsData
    {
        public int matchesPlayed = 0;
        public int matchesWon = 0;
        public int correctIdentifications = 0;
        public int wrongIdentifications = 0;
        public int missionsCompleted = 0;
        public int timesEliminated = 0;
    }
}
