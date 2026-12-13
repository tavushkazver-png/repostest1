using System;
using System.Collections.Generic;
using System.Linq;

namespace BlendIn.Core
{
    /// <summary>
    /// Pure map voting logic (spec section 29): three random candidate maps, one
    /// changeable vote per player, tie broken randomly among the leaders with the
    /// same seed used to pick candidates — deterministic and EditMode-testable.
    /// </summary>
    public sealed class MapVoteTally
    {
        private readonly IReadOnlyList<MapDefinition> _candidates;
        private readonly Dictionary<int, string> _votes = new Dictionary<int, string>();

        /// <summary>Creates the tally over the three candidate maps offered to players.</summary>
        public MapVoteTally(IReadOnlyList<MapDefinition> candidates, int seed)
        {
            if (candidates == null) throw new ArgumentNullException(nameof(candidates));
            if (candidates.Count == 0)
                throw new ArgumentException("Candidate list is empty.", nameof(candidates));

            // Guard against duplicate candidates — ids must be unique.
            if (candidates.Select(m => m?.MapId).Distinct().Count() != candidates.Count)
                throw new ArgumentException("Candidate list contains duplicates or nulls.", nameof(candidates));

            _candidates = candidates;
            Seed = seed;
        }

        /// <summary>Seed used to build this tally (candidates pick + tie break).</summary>
        public int Seed { get; }

        /// <summary>The offered candidates, in offer order.</summary>
        public IReadOnlyList<MapDefinition> Candidates => _candidates;

        /// <summary>Registers or changes a player's vote. Returns false for an unknown candidate.</summary>
        public bool Vote(int playerId, string mapId)
        {
            if (!IsCandidate(mapId))
                return false;
            _votes[playerId] = mapId;
            return true;
        }

        /// <summary>Removes a player's vote (e.g. a player left the lobby).</summary>
        public void WithdrawVote(int playerId) => _votes.Remove(playerId);

        /// <summary>Current vote count per candidate id, in candidate order.</summary>
        public IReadOnlyDictionary<string, int> Counts()
        {
            Dictionary<string, int> counts = new Dictionary<string, int>();
            foreach (MapDefinition candidate in _candidates)
                counts[candidate.MapId] = 0;
            foreach (string mapId in _votes.Values)
                counts[mapId]++;
            return counts;
        }

        /// <summary>
        /// Resolves the winner: highest count; ties broken by seeded random choice
        /// among the leaders (spec section 29).
        /// </summary>
        public MapDefinition ResolveWinner()
        {
            IReadOnlyDictionary<string, int> counts = Counts();
            int best = counts.Values.Max();
            List<MapDefinition> leaders = _candidates
                .Where(c => counts[c.MapId] == best)
                .ToList();
            return leaders.Count == 1
                ? leaders[0]
                : Utilities.SeededRandom.Choose(leaders, Seed);
        }

        private bool IsCandidate(string mapId) =>
            !string.IsNullOrEmpty(mapId) && _candidates.Any(c => c.MapId == mapId);
    }
}
