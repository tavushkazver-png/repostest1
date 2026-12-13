using System;
using System.Collections.Generic;

namespace BlendIn.Abilities
{
    /// <summary>
    /// Pure per-player cooldown bookkeeping for abilities (spec section 23).
    /// Tick-driven, no Unity APIs — EditMode-testable.
    /// </summary>
    public sealed class CooldownTracker
    {
        private readonly Dictionary<string, float> _remaining = new Dictionary<string, float>();

        /// <summary>Seconds left on <paramref name="abilityId"/>; 0 when ready.</summary>
        public float Remaining(string abilityId) =>
            _remaining.TryGetValue(abilityId, out float value) ? value : 0f;

        /// <summary>True when the ability can be activated right now.</summary>
        public bool IsReady(string abilityId) => Remaining(abilityId) <= 0f;

        /// <summary>Starts a cooldown; overwrites any running one.</summary>
        /// <exception cref="ArgumentOutOfRangeException">seconds is negative.</exception>
        public void Start(string abilityId, float seconds)
        {
            if (seconds < 0f)
                throw new ArgumentOutOfRangeException(nameof(seconds));
            _remaining[abilityId] = seconds;
        }

        /// <summary>Clears a cooldown (e.g. "Second Chance" style effects).</summary>
        public void Clear(string abilityId) => _remaining.Remove(abilityId);

        /// <summary>Advances every running cooldown; elapsed ones are removed.</summary>
        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f || _remaining.Count == 0)
                return;

            List<string> finished = null;
            foreach (KeyValuePair<string, float> pair in _remaining)
            {
                float next = pair.Value - deltaTime;
                if (next <= 0f)
                {
                    (finished ??= new List<string>()).Add(pair.Key);
                }
                else
                {
                    _remaining[pair.Key] = next;
                }
            }

            if (finished != null)
                foreach (string abilityId in finished)
                    _remaining.Remove(abilityId);
        }

        /// <summary>Removes all cooldowns.</summary>
        public void Reset() => _remaining.Clear();
    }
}
