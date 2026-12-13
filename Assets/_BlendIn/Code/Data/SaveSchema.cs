namespace BlendIn.Data
{
    /// <summary>
    /// Save schema contract (spec section 34: versioning, defaults, migration hook).
    /// Bump <see cref="CurrentVersion"/> whenever <see cref="PlayerProfileData"/> changes
    /// shape and add a migration step in <see cref="SaveService"/>.
    /// </summary>
    public static class SaveSchema
    {
        /// <summary>Current save schema version; v1 is the Phase 1 foundation layout.</summary>
        public const int CurrentVersion = 1;

        public const string DefaultPlayerName = "Agent";
        public const long StartingCoins = 500;

        /// <summary>File name inside Application.persistentDataPath.</summary>
        public const string ProfileFileName = "blend_in_profile.json";
    }
}
