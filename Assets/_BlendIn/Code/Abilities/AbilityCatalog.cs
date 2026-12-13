using UnityEngine;

namespace BlendIn.Abilities
{
    /// <summary>
    /// The full ability set (spec section 23: minimum 12). One catalog asset in
    /// <c>Config/Abilities/</c>; the Editor generator seeds the 12 launch abilities.
    /// </summary>
    [CreateAssetMenu(fileName = "AbilityCatalog", menuName = "BLEND IN/Abilities/Ability Catalog")]
    public sealed class AbilityCatalog : ScriptableObject
    {
        [Tooltip("All abilities. Ids must be unique — validated by HasUniqueIds().")]
        [SerializeField] private AbilityDefinition[] _abilities = System.Array.Empty<AbilityDefinition>();

        public AbilityDefinition[] Abilities => _abilities;

        /// <summary>Finds an ability by id; null when absent.</summary>
        public AbilityDefinition Find(string abilityId)
        {
            foreach (AbilityDefinition ability in _abilities)
                if (ability != null && ability.AbilityId == abilityId)
                    return ability;
            return null;
        }

        /// <summary>True when every entry is non-null with a non-empty unique id.</summary>
        public bool HasUniqueIds()
        {
            System.Collections.Generic.HashSet<string> seen =
                new System.Collections.Generic.HashSet<string>();
            foreach (AbilityDefinition ability in _abilities)
            {
                if (ability == null || string.IsNullOrWhiteSpace(ability.AbilityId))
                    return false;
                if (!seen.Add(ability.AbilityId))
                    return false;
            }
            return true;
        }
    }
}
