using System;
using System.Collections.Generic;
using BlendIn.Utilities;

namespace BlendIn.Events
{
    /// <summary>
    /// Pure event scheduling rules (spec section 22): respects per-event cooldowns,
    /// map support and exclusivity tags — only one event per tag may run at a time.
    /// Deterministic under a seed; EditMode-testable without scenes.
    /// </summary>
    public static class EventScheduler
    {
        /// <summary>
        /// Picks the next event to start: supported on the map, off cooldown, and
        /// not blocked by a running event with the same exclusivity tag.
        /// Returns null when nothing is eligible.
        /// </summary>
        public static RandomEventDefinition PickNext(
            IReadOnlyList<RandomEventDefinition> catalog,
            IReadOnlyList<RandomEventDefinition> running,
            IReadOnlyDictionary<string, float> secondsSinceLastRun,
            string sceneName,
            int seed)
        {
            if (catalog == null) throw new ArgumentNullException(nameof(catalog));
            if (running == null) throw new ArgumentNullException(nameof(running));
            if (secondsSinceLastRun == null) throw new ArgumentNullException(nameof(secondsSinceLastRun));

            HashSet<string> busyTags = new HashSet<string>();
            foreach (RandomEventDefinition active in running)
                if (!string.IsNullOrEmpty(active.ExclusivityTag))
                    busyTags.Add(active.ExclusivityTag);

            List<RandomEventDefinition> eligible = new List<RandomEventDefinition>();
            foreach (RandomEventDefinition definition in catalog)
            {
                if (definition == null || !definition.SupportsMap(sceneName))
                    continue;
                if (busyTags.Contains(definition.ExclusivityTag))
                    continue;
                if (secondsSinceLastRun.TryGetValue(definition.EventId, out float elapsed)
                    && elapsed < definition.CooldownSeconds)
                    continue;
                eligible.Add(definition);
            }

            return eligible.Count == 0 ? null : SeededRandom.Choose(eligible, seed);
        }

        /// <summary>True when starting <paramref name="candidate"/> would clash with a running event.</summary>
        public static bool IsCompatible(
            RandomEventDefinition candidate,
            IReadOnlyList<RandomEventDefinition> running)
        {
            if (candidate == null) throw new ArgumentNullException(nameof(candidate));
            if (running == null) throw new ArgumentNullException(nameof(running));
            if (string.IsNullOrEmpty(candidate.ExclusivityTag))
                return true;
            foreach (RandomEventDefinition active in running)
                if (active.ExclusivityTag == candidate.ExclusivityTag)
                    return false;
            return true;
        }
    }
}
