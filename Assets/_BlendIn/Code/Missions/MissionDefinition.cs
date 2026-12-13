using UnityEngine;

namespace BlendIn.Missions
{
    /// <summary>Secret mission difficulty tiers (spec section 13).</summary>
    public enum MissionDifficulty
    {
        Easy = 0,
        Medium = 1,
        Hard = 2,
        Special = 3
    }

    /// <summary>
    /// One secret mission template (spec section 13): unique id, description,
    /// difficulty, reward, supported maps, required interactables and completion rules.
    /// The concrete objective behaviour (triggers, deliveries, timers) is registered
    /// per mission type in Phase 2 — this asset carries the data contract.
    /// </summary>
    [CreateAssetMenu(fileName = "Mission_", menuName = "BLEND IN/Missions/Mission Definition")]
    public sealed class MissionDefinition : ScriptableObject
    {
        [Tooltip("Unique, stable identifier used by saves and the server.")]
        [SerializeField] private string _missionId = string.Empty;

        [Tooltip("Player-facing title.")]
        [SerializeField] private string _title = string.Empty;

        [TextArea(2, 4)]
        [SerializeField] private string _description = string.Empty;

        [SerializeField] private MissionDifficulty _difficulty = MissionDifficulty.Easy;

        [Tooltip("Points awarded in the round when completed.")]
        [Min(0)]
        [SerializeField] private int _scoreReward = 100;

        [Tooltip("Coins granted after the match when completed.")]
        [Min(0)]
        [SerializeField] private long _coinReward = 20;

        [Tooltip("XP granted after the match when completed.")]
        [Min(0)]
        [SerializeField] private long _xpReward = 30;

        [Tooltip("Scene names this mission can appear on; empty means every map.")]
        [SerializeField] private string[] _supportedMaps = System.Array.Empty<string>();

        [Tooltip("Interactable object ids the mission requires on the map.")]
        [SerializeField] private string[] _requiredInteractableIds = System.Array.Empty<string>();

        public string MissionId => _missionId;
        public string Title => _title;
        public string Description => _description;
        public MissionDifficulty Difficulty => _difficulty;
        public int ScoreReward => _scoreReward;
        public long CoinReward => _coinReward;
        public long XpReward => _xpReward;
        public string[] SupportedMaps => _supportedMaps;
        public string[] RequiredInteractableIds => _requiredInteractableIds;

        /// <summary>True when this mission may appear on the given map scene.</summary>
        public bool SupportsMap(string sceneName)
        {
            if (_supportedMaps == null || _supportedMaps.Length == 0)
                return true;
            return System.Array.IndexOf(_supportedMaps, sceneName) >= 0;
        }

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(_missionId))
                _missionId = name;
        }
    }
}
