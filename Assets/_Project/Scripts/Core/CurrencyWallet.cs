using System;

namespace WheelGame.Core
{
    /// <summary>
    /// Persistent premium currency (gold), used to revive after a bomb.
    /// Unlike <see cref="RewardInventory"/>, this survives lost runs.
    /// </summary>
    public sealed class CurrencyWallet
    {
        public long Gold { get; private set; }

        public event Action<long> Changed;

        public CurrencyWallet(long initialGold)
        {
            if (initialGold < 0)
                throw new ArgumentOutOfRangeException(nameof(initialGold));
            Gold = initialGold;
        }

        public void Add(long amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));
            Gold += amount;
            Changed?.Invoke(Gold);
        }

        public bool CanAfford(long cost) => cost >= 0 && Gold >= cost;

        public bool TrySpend(long cost)
        {
            if (cost < 0)
                throw new ArgumentOutOfRangeException(nameof(cost));
            if (Gold < cost)
                return false;

            Gold -= cost;
            Changed?.Invoke(Gold);
            return true;
        }
    }
}
