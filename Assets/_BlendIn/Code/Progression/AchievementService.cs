using System;
using System.Collections.Generic;
using BlendIn.Core;

namespace BlendIn.Progression
{
    /// <summary>
    /// Contract for long-term goals (spec section 35: achievements + daily missions).
    /// Achievement definitions become ScriptableObjects in Phase 7; the wiring points
    /// are defined now so systems publish the right data early.
    /// </summary>
    public interface IAchievementService : IService
    {
        /// <summary>Registers a stat-driven achievement progress bump.</summary>
        void ReportProgress(string achievementId, int amount);

        /// <summary>Achievement ids already unlocked.</summary>
        IReadOnlyCollection<string> Unlocked { get; }
    }

    /// <summary>
    /// Local achievement bookkeeping. Persistence lands in Phase 7 together with
    /// the achievement definition assets; the API is stable from Phase 1.
    /// </summary>
    public sealed class AchievementService : IAchievementService, IResettableService
    {
        private readonly IEventBus _events;
        private readonly HashSet<string> _unlocked = new HashSet<string>();

        /// <summary>Creates the service; unlocks are published on the bus.</summary>
        public AchievementService(IEventBus events)
        {
            _events = events ?? throw new ArgumentNullException(nameof(events));
        }

        /// <inheritdoc />
        public string Name => nameof(AchievementService);

        /// <inheritdoc />
        public IReadOnlyCollection<string> Unlocked => _unlocked;

        /// <inheritdoc />
        public void ReportProgress(string achievementId, int amount)
        {
            if (string.IsNullOrEmpty(achievementId))
                throw new ArgumentException("Achievement id is empty.", nameof(achievementId));
            // Threshold evaluation needs the definition assets (Phase 7); progress
            // reporting is recorded through the bus so the UI can already react.
            _events.Publish(new AchievementProgressMessage(achievementId, amount));
        }

        /// <inheritdoc />
        public void Reset()
        {
            // Unlock state is persistent, not per-round.
        }
    }

    /// <summary>Published on achievement progress.</summary>
    public struct AchievementProgressMessage
    {
        public AchievementProgressMessage(string achievementId, int amount)
        {
            AchievementId = achievementId;
            Amount = amount;
        }

        public string AchievementId { get; }
        public int Amount { get; }
    }
}
