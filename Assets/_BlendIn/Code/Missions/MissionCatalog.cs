using UnityEngine;

namespace BlendIn.Missions
{
    /// <summary>
    /// The full set of secret mission templates available in the game (spec section 13:
    /// minimum 25 templates at release). One catalog asset lives in <c>Config/Missions/</c>;
    /// the Editor generator seeds it with the Phase 2 starter set and it grows over time.
    /// </summary>
    [CreateAssetMenu(fileName = "MissionCatalog", menuName = "BLEND IN/Missions/Mission Catalog")]
    public sealed class MissionCatalog : ScriptableObject
    {
        [Tooltip("All mission templates. Ids must be unique — validated on save.")]
        [SerializeField] private MissionDefinition[] _missions = System.Array.Empty<MissionDefinition>();

        public MissionDefinition[] Missions => _missions;

        /// <summary>Finds a template by id; null when absent.</summary>
        public MissionDefinition Find(string missionId)
        {
            foreach (MissionDefinition mission in _missions)
                if (mission != null && mission.MissionId == missionId)
                    return mission;
            return null;
        }

        /// <summary>True when every template has a non-empty unique id.</summary>
        public bool HasUniqueIds()
        {
            System.Collections.Generic.HashSet<string> seen =
                new System.Collections.Generic.HashSet<string>();
            foreach (MissionDefinition mission in _missions)
            {
                if (mission == null || string.IsNullOrWhiteSpace(mission.MissionId))
                    return false;
                if (!seen.Add(mission.MissionId))
                    return false;
            }
            return true;
        }
    }
}
