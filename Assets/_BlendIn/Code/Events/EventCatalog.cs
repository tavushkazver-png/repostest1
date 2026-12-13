using UnityEngine;

namespace BlendIn.Events
{
    /// <summary>
    /// All random event templates (spec section 22). One catalog asset in
    /// <c>Config/Events/</c>, seeded by the Editor generator.
    /// </summary>
    [CreateAssetMenu(fileName = "EventCatalog", menuName = "BLEND IN/Events/Event Catalog")]
    public sealed class EventCatalog : ScriptableObject
    {
        [Tooltip("All event templates. Ids must be unique.")]
        [SerializeField] private RandomEventDefinition[] _events = System.Array.Empty<RandomEventDefinition>();

        public RandomEventDefinition[] Events => _events;

        /// <summary>True when every entry is non-null with a non-empty unique id.</summary>
        public bool HasUniqueIds()
        {
            System.Collections.Generic.HashSet<string> seen =
                new System.Collections.Generic.HashSet<string>();
            foreach (RandomEventDefinition definition in _events)
            {
                if (definition == null || string.IsNullOrWhiteSpace(definition.EventId))
                    return false;
                if (!seen.Add(definition.EventId))
                    return false;
            }
            return true;
        }
    }
}
