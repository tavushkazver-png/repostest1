using System;
using System.Collections.Generic;
using BlendIn.Core;

namespace BlendIn.Abilities
{
    /// <summary>
    /// Contract for the loadout and activation system (spec section 23):
    /// two active + one passive equipped, unlock levels respected, cooldowns ticked.
    /// </summary>
    public interface IAbilityService : IService
    {
        /// <summary>Sets the equipped loadout for a player; throws when the shape is illegal.</summary>
        void SetLoadout(int playerId, AbilityDefinition active1, AbilityDefinition active2, AbilityDefinition passive);

        /// <summary>Equipped abilities for the player, in [active1, active2, passive] order.</summary>
        IReadOnlyList<AbilityDefinition> GetLoadout(int playerId);

        /// <summary>Activates an equipped active ability if it is unlocked and off cooldown.</summary>
        /// <returns>true when activation succeeded.</returns>
        bool TryActivate(int playerId, string abilityId, int playerLevel);

        /// <summary>Seconds until the ability is ready (0 = ready).</summary>
        float CooldownRemaining(int playerId, string abilityId);

        /// <summary>Clears per-round ability state (loadouts stay with the profile).</summary>
        void Reset();
    }

    /// <summary>
    /// Local ability lifecycle. Runtime effects register per ability in Phase 5;
    /// Phase 3 moves activation validation server-side behind this interface.
    /// </summary>
    public sealed class AbilityService : IAbilityService, ITickableService, IResettableService
    {
        private const int MaxActiveSlots = 2;

        private readonly IEventBus _events;
        private readonly Dictionary<int, List<AbilityDefinition>> _loadouts =
            new Dictionary<int, List<AbilityDefinition>>();
        private readonly Dictionary<int, CooldownTracker> _cooldowns =
            new Dictionary<int, CooldownTracker>();

        /// <summary>Creates the service; activations are published on the bus.</summary>
        public AbilityService(IEventBus events)
        {
            _events = events ?? throw new ArgumentNullException(nameof(events));
        }

        /// <inheritdoc />
        public string Name => nameof(AbilityService);

        /// <inheritdoc />
        public void SetLoadout(
            int playerId,
            AbilityDefinition active1,
            AbilityDefinition active2,
            AbilityDefinition passive)
        {
            ValidateSlot(active1, AbilityKind.Active, nameof(active1));
            ValidateSlot(active2, AbilityKind.Active, nameof(active2));
            ValidateSlot(passive, AbilityKind.Passive, nameof(passive));

            List<AbilityDefinition> loadout = new List<AbilityDefinition> { active1, active2, passive };
            _loadouts[playerId] = loadout;
            _cooldowns[playerId] = new CooldownTracker();
        }

        /// <inheritdoc />
        public IReadOnlyList<AbilityDefinition> GetLoadout(int playerId) =>
            _loadouts.TryGetValue(playerId, out List<AbilityDefinition> loadout)
                ? loadout
                : (IReadOnlyList<AbilityDefinition>)Array.Empty<AbilityDefinition>();

        /// <inheritdoc />
        public bool TryActivate(int playerId, string abilityId, int playerLevel)
        {
            if (abilityId == null) throw new ArgumentNullException(nameof(abilityId));

            List<AbilityDefinition> loadout = RequireLoadout(playerId);
            AbilityDefinition ability = loadout.Find(a => a != null && a.AbilityId == abilityId);
            if (ability == null || ability.Kind != AbilityKind.Active)
                return false;
            if (!ability.IsUnlockedAt(playerLevel))
                return false;

            CooldownTracker cooldowns = _cooldowns[playerId];
            if (!cooldowns.IsReady(abilityId))
                return false;

            cooldowns.Start(abilityId, ability.CooldownSeconds);
            _events.Publish(new AbilityActivatedMessage(playerId, abilityId, ability.DurationSeconds));
            return true;
        }

        /// <inheritdoc />
        public float CooldownRemaining(int playerId, string abilityId) =>
            _cooldowns.TryGetValue(playerId, out CooldownTracker tracker)
                ? tracker.Remaining(abilityId)
                : 0f;

        /// <inheritdoc />
        public void Tick(float deltaTime)
        {
            foreach (CooldownTracker tracker in _cooldowns.Values)
                tracker.Tick(deltaTime);
        }

        /// <inheritdoc />
        public void Reset()
        {
            _loadouts.Clear();
            _cooldowns.Clear();
        }

        private List<AbilityDefinition> RequireLoadout(int playerId)
        {
            if (!_loadouts.TryGetValue(playerId, out List<AbilityDefinition> loadout))
                throw new InvalidOperationException($"No loadout set for player {playerId}.");
            return loadout;
        }

        private static void ValidateSlot(AbilityDefinition ability, AbilityKind kind, string slotName)
        {
            if (ability == null)
                throw new ArgumentNullException(slotName, "Loadout slots cannot be empty.");
            if (ability.Kind != kind)
                throw new ArgumentException(
                    $"Slot '{slotName}' requires a {kind} ability, got {ability.Kind}.", slotName);
        }
    }

    /// <summary>Published on successful ability activation.</summary>
    public struct AbilityActivatedMessage
    {
        public AbilityActivatedMessage(int playerId, string abilityId, float durationSeconds)
        {
            PlayerId = playerId;
            AbilityId = abilityId;
            DurationSeconds = durationSeconds;
        }

        public int PlayerId { get; }
        public string AbilityId { get; }
        public float DurationSeconds { get; }
    }
}
