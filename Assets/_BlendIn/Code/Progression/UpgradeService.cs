using System;
using System.Collections.Generic;
using BlendIn.Core;
using BlendIn.Data;

namespace BlendIn.Progression
{
    /// <summary>
    /// Contract for the upgrade tree (spec section 24): purchase validation against
    /// coins, prerequisites and max level. Implementations write purchased levels
    /// into the saved profile via SaveService.
    /// </summary>
    public interface IUpgradeService : IService
    {
        /// <summary>True when the player may buy the next level of the upgrade now.</summary>
        bool CanPurchase(UpgradeDefinition upgrade, PlayerProfileData profile);

        /// <summary>Cost of the player's next level of this upgrade.</summary>
        long CostOfNextLevel(UpgradeDefinition upgrade, PlayerProfileData profile);

        /// <summary>Current purchased level of the upgrade for the profile (0 = not owned).</summary>
        int LevelOf(string upgradeId, PlayerProfileData profile);
    }

    /// <summary>
    /// Pure purchase rules over the save profile. Coins are spent by the caller
    /// (EconomyService) so currency logic stays in one place.
    /// </summary>
    public sealed class UpgradeService : IUpgradeService
    {
        /// <inheritdoc />
        public string Name => nameof(UpgradeService);

        /// <inheritdoc />
        public bool CanPurchase(UpgradeDefinition upgrade, PlayerProfileData profile)
        {
            if (upgrade == null) throw new ArgumentNullException(nameof(upgrade));
            if (profile == null) throw new ArgumentNullException(nameof(profile));
            if (!PrerequisitesMet(upgrade, profile))
                return false;
            return profile.coins >= CostOfNextLevel(upgrade, profile);
        }

        /// <inheritdoc />
        public long CostOfNextLevel(UpgradeDefinition upgrade, PlayerProfileData profile)
        {
            if (upgrade == null) throw new ArgumentNullException(nameof(upgrade));
            return upgrade.CostForLevel(LevelOf(upgrade.UpgradeId, profile));
        }

        /// <inheritdoc />
        public int LevelOf(string upgradeId, PlayerProfileData profile)
        {
            if (string.IsNullOrEmpty(upgradeId))
                throw new ArgumentException("Upgrade id is empty.", nameof(upgradeId));
            if (profile == null) throw new ArgumentNullException(nameof(profile));

            foreach (UpgradeProgressData entry in profile.upgrades)
                if (entry.upgradeId == upgradeId)
                    return entry.level;
            return 0;
        }

        private static bool PrerequisitesMet(UpgradeDefinition upgrade, PlayerProfileData profile)
        {
            foreach (string prerequisiteId in upgrade.PrerequisiteIds)
            {
                // Prerequisite entries are plain ids; max level of the prerequisite is
                // validated against its own definition by the purchase flow in Phase 7.
                if (LevelOfStatic(prerequisiteId, profile) == 0)
                    return false;
            }
            return true;
        }

        private static int LevelOfStatic(string upgradeId, PlayerProfileData profile)
        {
            foreach (UpgradeProgressData entry in profile.upgrades)
                if (entry.upgradeId == upgradeId)
                    return entry.level;
            return 0;
        }
    }
}
