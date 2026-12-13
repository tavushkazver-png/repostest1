using System;
using System.Collections.Generic;
using BlendIn.Core;
using BlendIn.Data;

namespace BlendIn.Economy
{
    /// <summary>Contract for the persistent currency wallet and XP bookkeeping.</summary>
    public interface IEconomyService : IService
    {
        /// <summary>Current coin balance from the saved profile.</summary>
        long Coins { get; }

        /// <summary>Current level derived from total XP.</summary>
        int Level { get; }

        /// <summary>Total accumulated XP.</summary>
        long TotalXp { get; }

        /// <summary>Adds coins (negative to spend); refuses to go below zero.</summary>
        /// <returns>true when the balance changed.</returns>
        bool TrySpendCoins(long amount);

        /// <summary>Adds coins; clamps at zero.</summary>
        void AddCoins(long amount);

        /// <summary>Adds XP and returns true when this caused a level-up.</summary>
        bool AddXp(long amount);

        /// <summary>Grants the full match payout computed by <see cref="RewardTable"/>.</summary>
        RewardPayout GrantMatchRewards(MatchOutcome outcome, EconomyConfig config);

        /// <summary>Writes the wallet to the save file immediately.</summary>
        void Persist();
    }

    /// <summary>
    /// Local implementation backed by <c>BlendIn.Data.SaveService</c>. Phase 3 moves
    /// authoritative balance into the dedicated server; the interface stays.
    /// </summary>
    public sealed class EconomyService : IEconomyService, IInitializableService, IResettableService
    {
        private readonly IEventBus _events;
        private readonly SaveService _saves;

        /// <summary>Creates the service over the save system.</summary>
        public EconomyService(IEventBus events, SaveService saves)
        {
            _events = events ?? throw new ArgumentNullException(nameof(events));
            _saves = saves ?? throw new ArgumentNullException(nameof(saves));
        }

        /// <inheritdoc />
        public string Name => nameof(EconomyService);

        /// <inheritdoc />
        public void Initialize() { }

        /// <inheritdoc />
        public long Coins => _saves.Profile.coins;

        /// <inheritdoc />
        public int Level => LevelCurve.LevelFromTotalXp(_saves.Profile.totalXp);

        /// <inheritdoc />
        public long TotalXp => _saves.Profile.totalXp;

        /// <inheritdoc />
        public bool TrySpendCoins(long amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Use AddCoins to add.");
            if (amount > _saves.Profile.coins)
                return false;
            _saves.Profile.coins -= amount;
            _events.Publish(new CoinsChangedMessage(_saves.Profile.coins));
            return true;
        }

        /// <inheritdoc />
        public void AddCoins(long amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Use TrySpendCoins to spend.");
            _saves.Profile.coins += amount;
            _events.Publish(new CoinsChangedMessage(_saves.Profile.coins));
        }

        /// <inheritdoc />
        public bool AddXp(long amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "XP grants are non-negative.");
            long before = _saves.Profile.totalXp;
            _saves.Profile.totalXp += amount;
            bool leveled = LevelCurve.LevelUpOccurred(before, _saves.Profile.totalXp);
            _events.Publish(new XpChangedMessage(_saves.Profile.totalXp, Level));
            if (leveled)
                _events.Publish(new LevelUpMessage(Level));
            return leveled;
        }

        /// <inheritdoc />
        public RewardPayout GrantMatchRewards(MatchOutcome outcome, EconomyConfig config)
        {
            RewardPayout payout = RewardTable.Compute(outcome, config);
            AddCoins(payout.Coins);
            AddXp(payout.Xp);
            return payout;
        }

        /// <inheritdoc />
        public void Persist() => _saves.Save();

        /// <inheritdoc />
        public void Reset()
        {
            // Wallet is persistent state; nothing per-round to clear.
        }
    }

    /// <summary>Published whenever the coin balance changes.</summary>
    public struct CoinsChangedMessage
    {
        public CoinsChangedMessage(long newBalance) => NewBalance = newBalance;
        public long NewBalance { get; }
    }

    /// <summary>Published whenever XP changes; carries the current level.</summary>
    public struct XpChangedMessage
    {
        public XpChangedMessage(long newTotalXp, int newLevel)
        {
            NewTotalXp = newTotalXp;
            NewLevel = newLevel;
        }

        public long NewTotalXp { get; }
        public int NewLevel { get; }
    }

    /// <summary>Published exactly when the player reaches a new level.</summary>
    public struct LevelUpMessage
    {
        public LevelUpMessage(int newLevel) => NewLevel = newLevel;
        public int NewLevel { get; }
    }
}
