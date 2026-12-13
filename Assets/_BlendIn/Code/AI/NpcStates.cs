namespace BlendIn.AI
{
    /// <summary>
    /// High-level NPC behaviour states (spec section 12). The utility-AI brain and
    /// NavMesh driving land in Phase 2; this enum is the contract the brain implements
    /// and the animation layer consumes.
    /// </summary>
    public enum NpcStateId
    {
        /// <summary>Walking between behavior points along the NavMesh.</summary>
        Travel = 0,
        /// <summary>Performing a point interaction (sit, phone, coffee, window…).</summary>
        OccupyPoint = 1,
        /// <summary>Standing in a queue formed by an event or other players.</summary>
        Queue = 2,
        /// <summary>Reacting to a distraction or random event pull.</summary>
        React = 3,
        /// <summary>Group movement toward an event focus (spec section 22).</summary>
        FollowGroup = 4
    }

    /// <summary>
    /// Behaviour archetypes for the crowd (spec section 12). Archetypes weight the
    /// utility scores differently so the crowd feels varied without unique code per NPC.
    /// </summary>
    public enum NpcArchetype
    {
        /// <summary>Commutes between distant points, rarely stops.</summary>
        Commuter = 0,
        /// <summary>Prefers benches, phones and long occupations.</summary>
        Lounger = 1,
        /// <summary>Drawn to shops, windows and boards.</summary>
        Browser = 2,
        /// <summary>Social: joins groups, talks, queues.</summary>
        Socialite = 3
    }
}
