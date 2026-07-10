using UnityEngine;
using Zenject;
using FlappyBird.Core.Signals;
using FlappyBird.Core.Configs;
using FlappyBird.Gameplay.Player;

namespace FlappyBird.Gameplay.Collectables
{
    public class Coin : MonoBehaviour
    {
        private SignalBus _signalBus;
        private EconomyConfig _economyConfig;
        private CoinFactory _coinFactory;
        
        [Inject]
        private void Construct(SignalBus signalBus, EconomyConfig economyConfig, CoinFactory coinFactory)
        {
            _signalBus = signalBus;
            _economyConfig = economyConfig;
            _coinFactory = coinFactory;
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out PlayerTag playerTag))
            {
                _signalBus.Fire(new CoinCollectedSignal { Amount = _economyConfig.CoinValue });
                
                gameObject.SetActive(false);
            }
        }
    }
}