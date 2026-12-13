using System;
using System.Collections.Generic;
using BlendIn.Core;

namespace BlendIn.Events
{
    /// <summary>
    /// Contract for running random events during a round (spec section 22).
    /// </summary>
    public interface IEventService : IService
    {
        /// <summary>Begins event scheduling for the given map scene.</summary>
        void BeginRound(string sceneName, IReadOnlyList<RandomEventDefinition> catalog, int seed);

        /// <summary>Events currently running.</summary>
        IReadOnlyList<RandomEventDefinition> Running { get; }

        /// <summary>Ends every running event and clears cooldowns (spec: correct cleanup).</summary>
        void EndRound();
    }

    /// <summary>
    /// Local random event lifecycle. World effects (crowd pulls, closures, queues)
    /// register in Phase 5; this service owns timing, compatibility and cleanup now.
    /// </summary>
    public sealed class EventService : IEventService, ITickableService, IResettableService
    {
        private readonly IEventBus _events;
        private readonly List<RandomEventDefinition> _running = new List<RandomEventDefinition>();
        private readonly Dictionary<string, float> _secondsSinceLastRun = new Dictionary<string, float>();

        private IReadOnlyList<RandomEventDefinition> _catalog = Array.Empty<RandomEventDefinition>();
        private string _sceneName = string.Empty;
        private int _seed;
        private int _checks;
        private float _elapsed;

        /// <summary>Interval in seconds between scheduling checks; keeps AI/frame cost low.</summary>
        public const float CheckIntervalSeconds = 10f;

        /// <summary>Creates the service; event starts/ends are published on the bus.</summary>
        public EventService(IEventBus events)
        {
            _events = events ?? throw new ArgumentNullException(nameof(events));
        }

        /// <inheritdoc />
        public string Name => nameof(EventService);

        /// <inheritdoc />
        public IReadOnlyList<RandomEventDefinition> Running => _running;

        /// <inheritdoc />
        public void BeginRound(string sceneName, IReadOnlyList<RandomEventDefinition> catalog, int seed)
        {
            if (sceneName == null) throw new ArgumentNullException(nameof(sceneName));
            if (catalog == null) throw new ArgumentNullException(nameof(catalog));

            _sceneName = sceneName;
            _catalog = catalog;
            _seed = seed;
            _elapsed = 0f;
            _running.Clear();
            _secondsSinceLastRun.Clear();
        }

        /// <inheritdoc />
        public void Tick(float deltaTime)
        {
            if (_catalog.Count == 0)
                return;

            // Age cooldown timers and running events.
            _elapsed += deltaTime;
            List<string> keys = new List<string>(_secondsSinceLastRun.Keys);
            foreach (string key in keys)
                _secondsSinceLastRun[key] += deltaTime;

            for (int i = _running.Count - 1; i >= 0; i--)
            {
                // Duration expiry is tracked through the last-run timer in Phase 5;
                // here events end only via EndRound until world effects exist.
            }

            if (_elapsed < CheckIntervalSeconds)
                return;
            _elapsed = 0f;

            RandomEventDefinition next = EventScheduler.PickNext(
                _catalog, _running, _secondsSinceLastRun, _sceneName, _seed + (int)(_elapsed * 1000));
            if (next == null)
                return;

            _running.Add(next);
            _secondsSinceLastRun[next.EventId] = 0f;
            _events.Publish(new RandomEventStartedMessage(next.EventId, next.NotificationKey, next.DurationSeconds));
        }

        /// <inheritdoc />
        public void EndRound()
        {
            foreach (RandomEventDefinition definition in _running)
                _events.Publish(new RandomEventEndedMessage(definition.EventId));
            _running.Clear();
            _secondsSinceLastRun.Clear();
            _catalog = Array.Empty<RandomEventDefinition>();
            _sceneName = string.Empty;
        }

        /// <inheritdoc />
        public void Reset() => EndRound();
    }

    /// <summary>Published when an event starts; UI shows the notification.</summary>
    public struct RandomEventStartedMessage
    {
        public RandomEventStartedMessage(string eventId, string notificationKey, float durationSeconds)
        {
            EventId = eventId;
            NotificationKey = notificationKey;
            DurationSeconds = durationSeconds;
        }

        public string EventId { get; }
        public string NotificationKey { get; }
        public float DurationSeconds { get; }
    }

    /// <summary>Published when an event ends; systems release its resources.</summary>
    public struct RandomEventEndedMessage
    {
        public RandomEventEndedMessage(string eventId) => EventId = eventId;
        public string EventId { get; }
    }
}
