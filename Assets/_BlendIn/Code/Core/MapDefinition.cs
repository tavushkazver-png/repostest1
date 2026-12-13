using UnityEngine;

namespace BlendIn.Core
{
    /// <summary>
    /// One playable map (spec sections 15–20): scene name, display data for the
    /// voting screen, and NPC crowd size. One asset per map in <c>Config/Maps/</c>.
    /// </summary>
    [CreateAssetMenu(fileName = "Map_", menuName = "BLEND IN/Maps/Map Definition")]
    public sealed class MapDefinition : ScriptableObject
    {
        [Tooltip("Stable identifier used by voting, missions and the server.")]
        [SerializeField] private string _mapId = string.Empty;

        [Tooltip("Exact scene name (must match a .unity file in Scenes/ and Build Settings).")]
        [SerializeField] private string _sceneName = string.Empty;

        [SerializeField] private string _displayName = string.Empty;

        [TextArea(2, 4)]
        [SerializeField] private string _description = string.Empty;

        [Tooltip("The map's signature feature shown on the voting card.")]
        [SerializeField] private string _uniqueFeature = string.Empty;

        [Tooltip("NPC crowd size adapted to the map's footprint (spec: 60–150).")]
        [Min(MatchRules.MinNpcCount)]
        [Max(MatchRules.MaxNpcCount)]
        [SerializeField] private int _npcCount = 100;

        [Tooltip("Map voting preview artwork; assigned when Phase 4 art lands.")]
        [SerializeField] private Sprite _preview;

        public string MapId => _mapId;
        public string SceneName => _sceneName;
        public string DisplayName => _displayName;
        public string Description => _description;
        public string UniqueFeature => _uniqueFeature;
        public int NpcCount => _npcCount;
        public Sprite Preview => _preview;

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(_mapId))
                _mapId = name;
            if (string.IsNullOrWhiteSpace(_sceneName))
                _sceneName = name;
        }
    }
}
