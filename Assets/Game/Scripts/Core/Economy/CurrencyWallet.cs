using System;
using FlappyBird.Core.Signals;
using Zenject;

namespace FlappyBird.Core.Economy
{
    public class CurrencyWallet : ICurrencyWallet, IInitializable, IDisposable
    {
        private readonly SignalBus _signalBus;
        private int _balance;

        public int Balance => _balance;
        public event Action<int> BalanceChanged;

        public CurrencyWallet(SignalBus signalBus, int startBalance)
        {
            _signalBus = signalBus;
            _balance = startBalance;
        }

        public void Initialize()
        {
            _signalBus.Subscribe<CoinCollectedSignal>(OnCoinCollected);
        }

        public void Dispose()
        {
            _signalBus.Unsubscribe<CoinCollectedSignal>(OnCoinCollected);
        }

        public void Add(int amount)
        {
            _balance += amount;
            BalanceChanged?.Invoke(_balance);
        }

        public bool TrySpend(int amount)
        {
            if (_balance < amount) return false;
            _balance -= amount;
            BalanceChanged?.Invoke(_balance);
            return true;
        }

        private void OnCoinCollected(CoinCollectedSignal signal)
        {
            Add(signal.Amount);
        }
    }
}