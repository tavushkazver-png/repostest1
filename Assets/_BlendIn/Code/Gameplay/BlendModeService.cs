using System;
using BlendIn.Core;

namespace BlendIn.Gameplay
{
    /// <summary>
    /// Contract for the BLEND MODE toggle (spec section 11): activate a natural NPC
    /// behaviour to reduce suspiciousness. Never grants invisibility or invulnerability;
    /// any movement or special command cancels the action.
    /// </summary>
    public interface IBlendModeService : IService
    {
        /// <summary>Action currently performed by <paramref name="playerId"/>; None when not blending.</summary>
        BlendAction CurrentAction(int playerId);

        /// <summary>Activates a blend action; returns false when already blending with the same action.</summary>
        bool Activate(int playerId, BlendAction action);

        /// <summary>Ends the current blend action (movement, command, or round end).</summary>
        void Cancel(int playerId);

        /// <summary>Clears all per-round blend state.</summary>
        void Reset();
    }

    /// <summary>
    /// Local BLEND MODE state machine. Pure state bookkeeping — the visible behaviour
    /// (animations, context menu) is the Phase 2 presentation layer.
    /// </summary>
    public sealed class BlendModeService : IBlendModeService, IResettableService
    {
        private readonly System.Collections.Generic.Dictionary<int, BlendAction> _active =
            new System.Collections.Generic.Dictionary<int, BlendAction>();

        /// <inheritdoc />
        public string Name => nameof(BlendModeService);

        /// <inheritdoc />
        public BlendAction CurrentAction(int playerId) =>
            _active.TryGetValue(playerId, out BlendAction action) ? action : BlendAction.None;

        /// <inheritdoc />
        public bool Activate(int playerId, BlendAction action)
        {
            if (action == BlendAction.None)
                throw new ArgumentOutOfRangeException(nameof(action), "Use Cancel to stop blending.");
            if (_active.TryGetValue(playerId, out BlendAction current) && current == action)
                return false;
            _active[playerId] = action;
            return true;
        }

        /// <inheritdoc />
        public void Cancel(int playerId) => _active.Remove(playerId);

        /// <inheritdoc />
        public void Reset() => _active.Clear();
    }
}
