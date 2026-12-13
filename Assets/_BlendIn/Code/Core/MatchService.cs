using System;
using System.Collections.Generic;
using System.Linq;

namespace BlendIn.Core
{
    /// <summary>
    /// Contract for the round lifecycle: configuration validation, countdown timer,
    /// score bookkeeping and end detection (time expired or last player standing).
    /// Phase 1 implements the local simulation loop; the multiplayer authority moves
    /// into the host server in Phase 3 behind this same interface.
    /// </summary>
    public interface IMatchService : IService
    {
        /// <summary>True while a round is running.</summary>
        bool IsMatchRunning { get; }

        /// <summary>Seconds remaining in the current round; 0 when no match is running.</summary>
        float TimeRemaining { get; }

        /// <summary>Starts a round after validating the setup; throws on invalid configuration.</summary>
        void StartMatch(MatchConfig config, IReadOnlyList<int> playerIds);

        /// <summary>Applies a scoring event to the score book.</summary>
        void ApplyScore(ScoreEntry entry);

        /// <summary>Registers a player elimination (correct IDENTIFY or other elimination rule).</summary>
        void EliminatePlayer(int playerId);

        /// <summary>Score snapshot per player, best first.</summary>
        IReadOnlyList<PlayerScore> GetScores();

        /// <summary>Reason the current round ended; valid only right after <see cref="MatchEnded"/>.</summary>
        MatchEndReason? LastEndReason { get; }

        /// <summary>Raised once when the round ends, with the reason.</summary>
        event Action<MatchEndReason> MatchEnded;
    }

    /// <summary>
    /// Local round lifecycle implementation. Owns the countdown and the score book;
    /// delegates rule checks to the pure <see cref="MatchRules"/> helpers.
    /// </summary>
    public sealed class MatchService : IMatchService, ITickableService, IResettableService
    {
        private readonly IEventBus _events;
        private readonly Dictionary<int, int> _totals = new Dictionary<int, int>();
        private readonly Dictionary<int, int> _correct = new Dictionary<int, int>();
        private readonly Dictionary<int, int> _wrong = new Dictionary<int, int>();
        private readonly Dictionary<int, int> _missions = new Dictionary<int, int>();
        private readonly HashSet<int> _activePlayers = new HashSet<int>();

        private float _timeRemaining;
        private MatchEndReason? _lastEndReason;
        private bool _endRaised;

        /// <summary>Creates the service; <paramref name="events"/> carries round lifecycle messages.</summary>
        public MatchService(IEventBus events)
        {
            _events = events ?? throw new ArgumentNullException(nameof(events));
        }

        /// <inheritdoc />
        public string Name => nameof(MatchService);

        /// <inheritdoc />
        public bool IsMatchRunning { get; private set; }

        /// <inheritdoc />
        public float TimeRemaining => IsMatchRunning ? _timeRemaining : 0f;

        /// <inheritdoc />
        public MatchEndReason? LastEndReason => _lastEndReason;

        /// <inheritdoc />
        public event Action<MatchEndReason> MatchEnded;

        /// <summary>Raised for every applied score entry (HUD, results screen).</summary>
        public event Action<ScoreEntry> ScoreApplied;

        /// <inheritdoc />
        public void StartMatch(MatchConfig config, IReadOnlyList<int> playerIds)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));
            if (playerIds == null) throw new ArgumentNullException(nameof(playerIds));
            if (playerIds.Count == 0)
                throw new ArgumentException("Player list is empty.", nameof(playerIds));

            MatchRules.ValidationReport report = config.Validate();
            if (!report.IsValid)
                throw new InvalidOperationException($"Match config invalid: {report.Reason}");

            Reset();
            IsMatchRunning = true;
            _timeRemaining = config.DurationSeconds;
            foreach (int playerId in playerIds)
                _activePlayers.Add(playerId);
        }

        /// <inheritdoc />
        public void Tick(float deltaTime)
        {
            if (!IsMatchRunning)
                return;

            _timeRemaining -= deltaTime;
            if (_timeRemaining <= 0f)
            {
                _timeRemaining = 0f;
                EndMatch(MatchEndReason.TimeExpired);
            }
        }

        /// <inheritdoc />
        public void ApplyScore(ScoreEntry entry)
        {
            if (!IsMatchRunning)
                throw new InvalidOperationException("Cannot score outside a running match.");

            _totals[entry.PlayerId] = TotalOf(entry.PlayerId) + entry.Points;

            switch (entry.Category)
            {
                case ScoreCategory.CorrectIdentification:
                    _correct[entry.PlayerId] = CounterOf(_correct, entry.PlayerId) + 1;
                    break;
                case ScoreCategory.WrongIdentification:
                    _wrong[entry.PlayerId] = CounterOf(_wrong, entry.PlayerId) + 1;
                    break;
                case ScoreCategory.MissionCompleted:
                    _missions[entry.PlayerId] = CounterOf(_missions, entry.PlayerId) + 1;
                    break;
            }

            ScoreApplied?.Invoke(entry);
        }

        /// <inheritdoc />
        public void EliminatePlayer(int playerId)
        {
            if (!IsMatchRunning)
                throw new InvalidOperationException("Cannot eliminate outside a running match.");
            if (!_activePlayers.Remove(playerId))
                return;

            // Spec section 7: round ends when one active player remains.
            if (_activePlayers.Count == 1)
                EndMatch(MatchEndReason.LastPlayerStanding);
        }

        /// <summary>Players still active in the round.</summary>
        public IReadOnlyCollection<int> ActivePlayers => _activePlayers;

        /// <summary>Grants the survival bonus (spec section 7) to everyone still standing.</summary>
        public void GrantSurvivalBonus(int pointsPerSurvivor)
        {
            if (!IsMatchRunning)
                throw new InvalidOperationException("Survival bonus applies only inside a running match.");
            foreach (int playerId in _activePlayers.ToList())
                ApplyScore(new ScoreEntry(playerId, ScoreCategory.Survival, pointsPerSurvivor));
        }

        /// <inheritdoc />
        public IReadOnlyList<PlayerScore> GetScores()
        {
            List<PlayerScore> scores = new List<PlayerScore>(_totals.Count);
            foreach (KeyValuePair<int, int> pair in _totals)
            {
                scores.Add(new PlayerScore(
                    pair.Key,
                    pair.Value,
                    _correct.TryGetValue(pair.Key, out int c) ? c : 0,
                    _wrong.TryGetValue(pair.Key, out int w) ? w : 0,
                    _missions.TryGetValue(pair.Key, out int m) ? m : 0));
            }
            scores.Sort((a, b) => b.Total.CompareTo(a.Total));
            return scores;
        }

        /// <inheritdoc />
        public void Reset()
        {
            IsMatchRunning = false;
            _timeRemaining = 0f;
            _lastEndReason = null;
            _endRaised = false;
            _totals.Clear();
            _correct.Clear();
            _wrong.Clear();
            _missions.Clear();
            _activePlayers.Clear();
        }

        private void EndMatch(MatchEndReason reason)
        {
            if (_endRaised) return;
            _endRaised = true;
            _lastEndReason = reason;
            IsMatchRunning = false;
            _events.Publish(new MatchEndedMessage(reason));
            MatchEnded?.Invoke(reason);
        }

        private int TotalOf(int playerId) =>
            _totals.TryGetValue(playerId, out int total) ? total : 0;

        private static int CounterOf(Dictionary<int, int> source, int playerId) =>
            source.TryGetValue(playerId, out int count) ? count : 0;
    }

    /// <summary>Published on the bus when a round ends.</summary>
    public struct MatchEndedMessage
    {
        public MatchEndedMessage(MatchEndReason reason) => Reason = reason;
        public MatchEndReason Reason { get; }
    }
}
