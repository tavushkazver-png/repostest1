using System;
using System.Collections.Generic;
using BlendIn.Utilities;

namespace BlendIn.Missions
{
    /// <summary>
    /// Pure mission-set generation (spec section 13: only missions the current map
    /// supports, no duplicates, mixed difficulty). Given the catalog and a map scene,
    /// returns a deterministic set for the seed — EditMode-testable without Unity scenes.
    /// </summary>
    public static class MissionGenerator
    {
        /// <summary>
        /// Picks up to <paramref name="count"/> missions valid for <paramref name="sceneName"/>,
        /// favouring a spread across difficulties. Throws when the map supports fewer
        /// missions than requested — callers decide the fallback.
        /// </summary>
        public static List<MissionDefinition> Generate(
            MissionCatalog catalog,
            string sceneName,
            int count,
            int seed)
        {
            if (catalog == null) throw new ArgumentNullException(nameof(catalog));
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));

            List<MissionDefinition> supported = new List<MissionDefinition>();
            foreach (MissionDefinition mission in catalog.Missions)
                if (mission != null && mission.SupportsMap(sceneName))
                    supported.Add(mission);

            if (supported.Count < count)
                throw new InvalidOperationException(
                    $"Map '{sceneName}' supports {supported.Count} missions, requested {count}.");

            // Round-robin over difficulties for a spread, then fill from a seeded shuffle.
            List<MissionDefinition> spread = PickWithDifficultySpread(supported, count);
            List<MissionDefinition> shuffled = SeededRandom.Shuffled(spread, seed);
            List<MissionDefinition> result = shuffled.GetRange(0, count);
            return result;
        }

        /// <summary>True when the candidate set is valid for the map: supported, unique ids, no nulls.</summary>
        public static bool Validate(IReadOnlyList<MissionDefinition> missions, string sceneName)
        {
            if (missions == null)
                return false;
            HashSet<string> ids = new HashSet<string>();
            foreach (MissionDefinition mission in missions)
            {
                if (mission == null)
                    return false;
                if (!mission.SupportsMap(sceneName))
                    return false;
                if (string.IsNullOrWhiteSpace(mission.MissionId))
                    return false;
                if (!ids.Add(mission.MissionId))
                    return false;
            }
            return true;
        }

        private static List<MissionDefinition> PickWithDifficultySpread(
            List<MissionDefinition> supported,
            int count)
        {
            // Bucket by difficulty, take evenly, then shuffle for the final order.
            List<MissionDefinition> easy = new List<MissionDefinition>();
            List<MissionDefinition> medium = new List<MissionDefinition>();
            List<MissionDefinition> hard = new List<MissionDefinition>();
            List<MissionDefinition> special = new List<MissionDefinition>();
            foreach (MissionDefinition mission in supported)
            {
                switch (mission.Difficulty)
                {
                    case MissionDifficulty.Easy: easy.Add(mission); break;
                    case MissionDifficulty.Medium: medium.Add(mission); break;
                    case MissionDifficulty.Hard: hard.Add(mission); break;
                    case MissionDifficulty.Special: special.Add(mission); break;
                }
            }

            List<MissionDefinition> buckets = new List<MissionDefinition>();
            List<List<MissionDefinition>> order = new List<List<MissionDefinition>>
            {
                easy, medium, hard, special
            };

            bool added = true;
            while (buckets.Count < count && added)
            {
                added = false;
                foreach (List<MissionDefinition> bucket in order)
                {
                    if (buckets.Count >= count)
                        break;
                    if (bucket.Count > 0)
                    {
                        buckets.Add(bucket[0]);
                        bucket.RemoveAt(0);
                        added = true;
                    }
                }
            }

            if (buckets.Count < count)
            {
                // Some difficulties empty on this map: fill from whatever remains.
                List<MissionDefinition> remainder = new List<MissionDefinition>();
                remainder.AddRange(easy);
                remainder.AddRange(medium);
                remainder.AddRange(hard);
                remainder.AddRange(special);
                buckets.AddRange(remainder.GetRange(0, Math.Min(count - buckets.Count, remainder.Count)));
            }

            return buckets;
        }
    }
}
