using UnityEngine;

namespace BlendIn.Abilities
{
    /// <summary>Ability slot semantics (spec section 23: two active + one passive equipped).</summary>
    public enum AbilityKind
    {
        /// <summary>Player-triggered with a cooldown.</summary>
        Active = 0,
        /// <summary>Always-on effect while equipped.</summary>
        Passive = 1
    }

    /// <summary>
    /// One ability definition (spec section 23). The 12 launch abilities are seeded
    /// as assets by the Editor generator; their runtime effects register in Phase 5.
    /// No ability may reveal exact positions of all players or guarantee a win.
    /// </summary>
    [CreateAssetMenu(fileName = "Ability_", menuName = "BLEND IN/Abilities/Ability Definition")]
    public sealed class AbilityDefinition : ScriptableObject
    {
        [Tooltip("Unique, stable identifier used by loadouts and saves.")]
        [SerializeField] private string _abilityId = string.Empty;

        [SerializeField] private string _displayName = string.Empty;

        [TextArea(2, 4)]
        [SerializeField] private string _description = string.Empty;

        [SerializeField] private AbilityKind _kind = AbilityKind.Active;

        [Tooltip("Cooldown in seconds after activation; ignored for passives.")]
        [Min(0f)]
        [SerializeField] private float _cooldownSeconds = 30f;

        [Tooltip("Effect duration in seconds; 0 for instant effects.")]
        [Min(0f)]
        [SerializeField] private float _durationSeconds = 5f;

        [Tooltip("Player level required to unlock (spec section 23: unlock conditions).")]
        [Min(1)]
        [SerializeField] private int _unlockLevel = 1;

        public string AbilityId => _abilityId;
        public string DisplayName => _displayName;
        public string Description => _description;
        public AbilityKind Kind => _kind;
        public float CooldownSeconds => _cooldownSeconds;
        public float DurationSeconds => _durationSeconds;
        public int UnlockLevel => _unlockLevel;

        /// <summary>True when the given level satisfies the unlock condition.</summary>
        public bool IsUnlockedAt(int playerLevel) => playerLevel >= _unlockLevel;

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(_abilityId))
                _abilityId = name;
            if (_kind == AbilityKind.Passive)
                _cooldownSeconds = 0f;
        }
    }
}
