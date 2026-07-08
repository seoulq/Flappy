using System;

namespace FlappyBird.Core.Economy
{
    public interface ICurrencyWallet
    {
        int Balance { get; }
        event Action<int> BalanceChanged;
        void Add(int amount);
        bool TrySpend(int amount);
    }
}