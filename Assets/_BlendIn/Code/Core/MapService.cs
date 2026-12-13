using System;
using System.Collections.Generic;
using System.Linq;

namespace BlendIn.Core
{
    /// <summary>
    /// Contract for map availability, voting and selection (spec section 29).
    /// The implementation holds the map catalog; the Editor generator keeps the
    /// catalog asset in sync with <see cref="SceneNames"/>.
    /// </summary>
    public interface IMapService : IService
    {
        /// <summary>All registered maps.</summary>
        IReadOnlyList<MapDefinition> Maps { get; }

        /// <summary>Offers three random playable maps for the voting screen.</summary>
        MapVoteTally StartVoting(IReadOnlyList<MapDefinition> availableMaps, int seed);

        /// <summary>Resolves the voted map scene name for MatchLoadingState.</summary>
        string ResolveSceneName(MapVoteTally tally);
    }

    /// <summary>Local map service. Phase 3 moves vote aggregation server-side; the tally logic is already pure.</summary>
    public sealed class MapService : IMapService, IResettableService
    {
        private readonly List<MapDefinition> _maps = new List<MapDefinition>();

        /// <inheritdoc />
        public string Name => nameof(MapService);

        /// <inheritdoc />
        public IReadOnlyList<MapDefinition> Maps => _maps;

        /// <summary>Registers a map; called from the catalog loader at boot.</summary>
        public void RegisterMap(MapDefinition map)
        {
            if (map == null) throw new ArgumentNullException(nameof(map));
            if (_maps.Any(m => m.MapId == map.MapId))
                throw new InvalidOperationException($"Map already registered: {map.MapId}");
            _maps.Add(map);
        }

        /// <inheritdoc />
        public MapVoteTally StartVoting(IReadOnlyList<MapDefinition> availableMaps, int seed)
        {
            if (availableMaps == null) throw new ArgumentNullException(nameof(availableMaps));
            if (availableMaps.Count < 3)
                throw new InvalidOperationException(
                    $"Map voting needs at least 3 available maps, got {availableMaps.Count}.");

            List<MapDefinition> candidates =
                Utilities.SeededRandom.PickDistinct(availableMaps.ToList(), 3, seed);
            return new MapVoteTally(candidates, seed);
        }

        /// <inheritdoc />
        public string ResolveSceneName(MapVoteTally tally)
        {
            if (tally == null) throw new ArgumentNullException(nameof(tally));
            MapDefinition winner = tally.ResolveWinner();
            return winner.SceneName;
        }

        /// <inheritdoc />
        public void Reset()
        {
            // Map catalog is persistent configuration; nothing per-round.
        }
    }
}
