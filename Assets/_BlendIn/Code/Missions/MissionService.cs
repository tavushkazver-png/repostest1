using System;
using BlendIn.Core;

namespace BlendIn.Missions
{
    /// <summary>
    /// Contract for assigning and tracking secret missions during a round
    /// (spec section 13: progress, server verification of completion).
    /// </summary>
    public interface IMissionService : IService
    {
        /// <summary>Assigns a fresh mission set for the round to a player.</summary>
        void AssignMissions(int playerId, System.Collections.Generic.IReadOnlyList<MissionDefinition> missions);

        /// <summary>Reports progress toward a mission (0..1) — clamped internally.</summary>
        void ReportProgress(int playerId, string missionId, float progress01);

        /// <summary>Marks a mission complete; grants its round score through the match service.</summary>
        void CompleteMission(int playerId, string missionId);

        /// <summary>Missions currently assigned to the player.</summary>
        System.Collections.Generic.IReadOnlyList<MissionDefinition> AssignedMissions(int playerId);

        /// <summary>Clears per-round mission state.</summary>
        void Reset();
    }

    /// <summary>
    /// Local mission lifecycle. Completion routing into MatchService scoring happens
    /// via the event bus; Phase 3 adds server verification of the completion claims.
    /// </summary>
    public sealed class MissionService : IMissionService, IResettableService
    {
        private readonly IEventBus _events;
        private readonly System.Collections.Generic.Dictionary<
            int, System.Collections.Generic.Dictionary<string, MissionDefinition>> _assigned =
            new System.Collections.Generic.Dictionary<int, System.Collections.Generic.Dictionary<string, MissionDefinition>>();
        private readonly System.Collections.Generic.Dictionary<
            int, System.Collections.Generic.HashSet<string>> _completed =
            new System.Collections.Generic.Dictionary<int, System.Collections.Generic.HashSet<string>>();

        /// <summary>Creates the service; completion events are published on the bus.</summary>
        public MissionService(IEventBus events)
        {
            _events = events ?? throw new ArgumentNullException(nameof(events));
        }

        /// <inheritdoc />
        public string Name => nameof(MissionService);

        /// <inheritdoc />
        public void AssignMissions(
            int playerId,
            System.Collections.Generic.IReadOnlyList<MissionDefinition> missions)
        {
            if (missions == null)
                throw new ArgumentNullException(nameof(missions));

            System.Collections.Generic.Dictionary<string, MissionDefinition> set =
                new System.Collections.Generic.Dictionary<string, MissionDefinition>();
            foreach (MissionDefinition mission in missions)
            {
                if (mission == null)
                    throw new ArgumentException("Mission list contains a null entry.", nameof(missions));
                set[mission.MissionId] = mission;
            }
            _assigned[playerId] = set;
            _completed[playerId] = new System.Collections.Generic.HashSet<string>();
        }

        /// <inheritdoc />
        public void ReportProgress(int playerId, string missionId, float progress01)
        {
            RequireAssigned(playerId, missionId);
            progress01 = Math.Clamp(progress01, 0f, 1f);
            _events.Publish(new MissionProgressMessage(playerId, missionId, progress01));
        }

        /// <inheritdoc />
        public void CompleteMission(int playerId, string missionId)
        {
            MissionDefinition mission = RequireAssigned(playerId, missionId);
            if (!_completed[playerId].Add(missionId))
                return; // Double completion is ignored, not rewarded twice.
            _events.Publish(new MissionCompletedMessage(playerId, missionId, mission.ScoreReward));
        }

        /// <inheritdoc />
        public System.Collections.Generic.IReadOnlyList<MissionDefinition> AssignedMissions(int playerId)
        {
            return _assigned.TryGetValue(playerId, out System.Collections.Generic.Dictionary<string, MissionDefinition> set)
                ? new System.Collections.Generic.List<MissionDefinition>(set.Values)
                : (System.Collections.Generic.IReadOnlyList<MissionDefinition>)Array.Empty<MissionDefinition>();
        }

        /// <summary>True when the player has already completed the mission this round.</summary>
        public bool IsCompleted(int playerId, string missionId) =>
            _completed.TryGetValue(playerId, out System.Collections.Generic.HashSet<string> done)
            && done.Contains(missionId);

        /// <inheritdoc />
        public void Reset()
        {
            _assigned.Clear();
            _completed.Clear();
        }

        private MissionDefinition RequireAssigned(int playerId, string missionId)
        {
            if (!_assigned.TryGetValue(playerId, out System.Collections.Generic.Dictionary<string, MissionDefinition> set)
                || !set.TryGetValue(missionId, out MissionDefinition mission))
                throw new InvalidOperationException(
                    $"Mission '{missionId}' is not assigned to player {playerId}.");
            return mission;
        }
    }

    /// <summary>Published on incremental mission progress.</summary>
    public struct MissionProgressMessage
    {
        public MissionProgressMessage(int playerId, string missionId, float progress01)
        {
            PlayerId = playerId;
            MissionId = missionId;
            Progress01 = progress01;
        }

        public int PlayerId { get; }
        public string MissionId { get; }
        public float Progress01 { get; }
    }

    /// <summary>Published once when a mission completes; carries its score reward.</summary>
    public struct MissionCompletedMessage
    {
        public MissionCompletedMessage(int playerId, string missionId, int scoreReward)
        {
            PlayerId = playerId;
            MissionId = missionId;
            ScoreReward = scoreReward;
        }

        public int PlayerId { get; }
        public string MissionId { get; }
        public int ScoreReward { get; }
    }
}
