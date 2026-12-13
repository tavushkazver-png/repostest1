using UnityEngine;

namespace BlendIn.Progression
{
    /// <summary>Development tracks from spec section 24.</summary>
    public enum UpgradeTrack
    {
        /// <summary>Disguise and blending improvements.</summary>
        Stealth = 0,
        /// <summary>Observation and limited-information improvements.</summary>
        Observation = 1,
        /// <summary>Utility ability improvements.</summary>
        Utility = 2
    }

    /// <summary>
    /// One upgrade node (spec section 24: min 24 nodes at release; id, icon, name,
    /// description, cost, prerequisites, max level, real gameplay effect). Horizontal
    /// progression — no pay-to-win, no crushing advantage for veterans.
    /// </summary>
    [CreateAssetMenu(fileName = "Upgrade_", menuName = "BLEND IN/Progression/Upgrade Node")]
    public sealed class UpgradeDefinition : ScriptableObject
    {
        [Tooltip("Unique, stable identifier stored in the save file.")]
        [SerializeField] private string _upgradeId = string.Empty;

        [SerializeField] private string _displayName = string.Empty;

        [TextArea(2, 4)]
        [SerializeField] private string _description = string.Empty;

        [SerializeField] private UpgradeTrack _track = UpgradeTrack.Utility;

        [Tooltip("Cost in Coins of the FIRST level; further levels multiply by CostGrowth.")]
        [Min(0)]
        [SerializeField] private long _baseCost = 200;

        [Tooltip("Cost multiplier for each subsequent level (1.5 = +50% per level).")]
        [Min(1f)]
        [SerializeField] private float _costGrowth = 1.5f;

        [Min(1)]
        [SerializeField] private int _maxLevel = 3;

        [Tooltip("Upgrade ids that must reach max level before this one can be bought.")]
        [SerializeField] private string[] _prerequisiteIds = System.Array.Empty<string>();

        public string UpgradeId => _upgradeId;
        public string DisplayName => _displayName;
        public string Description => _description;
        public UpgradeTrack Track => _track;
        public long BaseCost => _baseCost;
        public float CostGrowth => _costGrowth;
        public int MaxLevel => _maxLevel;
        public string[] PrerequisiteIds => _prerequisiteIds;

        /// <summary>Cost of the next purchase from the given current level.</summary>
        public long CostForLevel(int currentLevel)
        {
            if (currentLevel < 0)
                throw new System.ArgumentOutOfRangeException(nameof(currentLevel));
            if (currentLevel >= _maxLevel)
                throw new System.InvalidOperationException(
                    $"Upgrade '{_upgradeId}' is already at max level {_maxLevel}.");
            double cost = _baseCost * System.Math.Pow(_costGrowth, currentLevel);
            return (long)System.Math.Ceiling(cost);
        }

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(_upgradeId))
                _upgradeId = name;
        }
    }
}
