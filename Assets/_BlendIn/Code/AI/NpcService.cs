using System;
using BlendIn.Core;

namespace BlendIn.AI
{
    /// <summary>
    /// Contract for the NPC crowd lifecycle (spec section 40: NPCService). Spawning
    /// uses object pooling and per-map NPC counts (spec sections 12, 41); the pool
    /// and NavMesh behaviours land in Phase 2.
    /// </summary>
    public interface INpcService : IService
    {
        /// <summary>Registers the crowd size for the round (validated against MatchRules).</summary>
        void BeginRound(int npcCount, NpcArchetype[] archetypeMix);

        /// <summary>Spawned-and-alive NPC count for the current round.</summary>
        int AliveCount { get; }

        /// <summary>Releases the crowd back to the pool and clears per-round state.</summary>
        void EndRound();
    }

    /// <summary>Phase 1 bookkeeping implementation; spawning is Phase 2.</summary>
    public sealed class NpcService : INpcService, IResettableService
    {
        /// <inheritdoc />
        public string Name => nameof(NpcService);

        /// <inheritdoc />
        public int AliveCount { get; private set; }

        /// <inheritdoc />
        public void BeginRound(int npcCount, NpcArchetype[] archetypeMix)
        {
            MatchRules.ValidationReport report = MatchRules.ValidateNpcCount(npcCount);
            if (!report.IsValid)
                throw new InvalidOperationException($"NPC count invalid: {report.Reason}");
            AliveCount = npcCount;
        }

        /// <inheritdoc />
        public void EndRound() => AliveCount = 0;

        /// <inheritdoc />
        public void Reset() => AliveCount = 0;
    }
}
