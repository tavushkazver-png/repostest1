using UnityEngine;

namespace BlendIn.Events
{
    /// <summary>
    /// One random event template (spec section 22): duration, cooldown, allowed maps,
    /// compatibility tag, effect description and cleanup rules. The 15 launch events
    /// (Crowd Rush, Phone Notification, Attention Shift, Power Interruption, Quiet Moment,
    /// Group Movement, Lost Item, Temporary Closure, VIP Visitor, Schedule Change,
    /// Security Announcement, Unexpected Queue, Public Performance, Coffee Break,
    /// Distraction) are seeded as assets by the Editor generator; their world effects
    /// activate in Phase 5.
    /// </summary>
    [CreateAssetMenu(fileName = "Event_", menuName = "BLEND IN/Events/Random Event Definition")]
    public sealed class RandomEventDefinition : ScriptableObject
    {
        [Tooltip("Unique, stable identifier used by scheduling and telemetry.")]
        [SerializeField] private string _eventId = string.Empty;

        [SerializeField] private string _displayName = string.Empty;

        [TextArea(2, 4)]
        [SerializeField] private string _description = string.Empty;

        [Tooltip("How long the event lasts, in seconds.")]
        [Min(1f)]
        [SerializeField] private float _durationSeconds = 30f;

        [Tooltip("Minimum seconds after any event before this one may run again.")]
        [Min(0f)]
        [SerializeField] private float _cooldownSeconds = 60f;

        [Tooltip("Scene names this event can occur on; empty means every map.")]
        [SerializeField] private string[] _supportedMaps = System.Array.Empty<string>();

        [Tooltip("Events with the same tag never run at the same time (spec: incompatible events).")]
        [SerializeField] private string _exclusivityTag = string.Empty;

        [Tooltip("Notification text key shown to players when the event starts.")]
        [SerializeField] private string _notificationKey = string.Empty;

        public string EventId => _eventId;
        public string DisplayName => _displayName;
        public string Description => _description;
        public float DurationSeconds => _durationSeconds;
        public float CooldownSeconds => _cooldownSeconds;
        public string[] SupportedMaps => _supportedMaps;
        public string ExclusivityTag => _exclusivityTag;
        public string NotificationKey => _notificationKey;

        /// <summary>True when the event may occur on the given map scene.</summary>
        public bool SupportsMap(string sceneName)
        {
            if (_supportedMaps == null || _supportedMaps.Length == 0)
                return true;
            return System.Array.IndexOf(_supportedMaps, sceneName) >= 0;
        }

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(_eventId))
                _eventId = name;
        }
    }
}
