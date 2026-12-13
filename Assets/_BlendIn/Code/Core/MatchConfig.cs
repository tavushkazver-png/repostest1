using UnityEngine;

namespace BlendIn.Core
{
    /// <summary>
    /// ScriptableObject holding the tunable match setup the services validate against.
    /// One instance lives in <c>Assets/_BlendIn/Config/</c> (created by the Editor
    /// generator) and is referenced by the bootstrap scene wiring.
    /// </summary>
    [CreateAssetMenu(
        fileName = "MatchConfig",
        menuName = "BLEND IN/Core/Match Config")]
    public sealed class MatchConfig : ScriptableObject
    {
        [Header("Players (spec section 7: 2–16, recommended 6–12)")]
        [Min(MatchRules.MinPlayers)]
        [Max(MatchRules.MaxPlayers)]
        [SerializeField] private int _playerCount = 8;

        [Header("Duration (spec section 7: 6–8 minutes)")]
        [Min(MatchRules.MinDurationSeconds)]
        [Max(MatchRules.MaxDurationSeconds)]
        [SerializeField] private float _durationSeconds = 7f * 60f;

        [Header("NPC crowd (spec section 7: 60–150)")]
        [Min(MatchRules.MinNpcCount)]
        [Max(MatchRules.MaxNpcCount)]
        [SerializeField] private int _npcCount = 100;

        public int PlayerCount => _playerCount;
        public float DurationSeconds => _durationSeconds;
        public int NpcCount => _npcCount;

        /// <summary>Runs <see cref="MatchRules.Validate"/> over the serialized values.</summary>
        public MatchRules.ValidationReport Validate() =>
            MatchRules.Validate(_playerCount, _durationSeconds, _npcCount);

        private void OnValidate() => _durationSeconds = Mathf.Clamp(
            _durationSeconds, MatchRules.MinDurationSeconds, MatchRules.MaxDurationSeconds);
    }
}
