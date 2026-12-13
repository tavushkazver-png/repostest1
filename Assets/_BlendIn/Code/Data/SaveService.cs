using System;
using System.IO;
using UnityEngine;

namespace BlendIn.Data
{
    /// <summary>
    /// JSON file persistence to Application.persistentDataPath (spec section 34).
    /// Handles missing files, corrupt JSON and schema migration explicitly — errors
    /// are surfaced, never swallowed.
    /// </summary>
    public sealed class SaveService : BlendIn.Core.IService
    {
        /// <inheritdoc />
        public string Name => nameof(SaveService);

        private PlayerProfileData _cached;

        /// <summary>The profile currently in memory; loaded lazily on first access.</summary>
        public PlayerProfileData Profile
        {
            get
            {
                if (_cached == null)
                    _cached = Load();
                return _cached;
            }
        }

        /// <summary>Resolves the profile file path; separate method so tests can document layout.</summary>
        public string ProfilePath => Path.Combine(Application.persistentDataPath, SaveSchema.ProfileFileName);

        /// <summary>Loads the profile, applying schema migrations; returns defaults when absent.</summary>
        /// <exception cref="InvalidOperationException">File exists but is corrupt and unreadable.</exception>
        public PlayerProfileData Load()
        {
            if (!File.Exists(ProfilePath))
                return CreateDefault();

            string json = File.ReadAllText(ProfilePath);
            PlayerProfileData profile;
            try
            {
                profile = JsonUtility.FromJson<PlayerProfileData>(json);
            }
            catch (Exception exception)
            {
                throw new InvalidOperationException(
                    $"Save file is corrupt: {ProfilePath}. {exception.Message}", exception);
            }

            if (profile == null)
                throw new InvalidOperationException($"Save file parsed to null: {ProfilePath}.");

            Migrate(profile);
            _cached = profile;
            return profile;
        }

        /// <summary>Writes the in-memory profile to disk with the current schema version.</summary>
        public void Save()
        {
            if (_cached == null)
                _cached = CreateDefault();
            _cached.schemaVersion = SaveSchema.CurrentVersion;
            File.WriteAllText(ProfilePath, JsonUtility.ToJson(_cached, prettyPrint: true));
        }

        /// <summary>Replaces the in-memory profile (tests, "reset profile" setting).</summary>
        public void OverwriteProfile(PlayerProfileData profile)
        {
            _cached = profile ?? throw new ArgumentNullException(nameof(profile));
        }

        /// <summary>Creates a fresh profile with schema defaults.</summary>
        public PlayerProfileData CreateDefault() => new PlayerProfileData();

        /// <summary>
        /// Brings an older profile up to <see cref="SaveSchema.CurrentVersion"/>.
        /// v1 is the first layout, so nothing to do yet; each future version gets
        /// an explicit step here in order.
        /// </summary>
        private void Migrate(PlayerProfileData profile)
        {
            if (profile.schemaVersion > SaveSchema.CurrentVersion)
                throw new InvalidOperationException(
                    $"Save version {profile.schemaVersion} is newer than supported {SaveSchema.CurrentVersion}.");
            // v1 → v1: no-op. Future migrations chain here.
        }
    }
}
