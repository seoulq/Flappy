using UnityEngine;
using Zenject;
using FlappyBird.Core.Signals;
using FlappyBird.Core.Configs;

namespace FlappyBird.Gameplay.Collectables
{
    public class Coin : MonoBehaviour
    {
        [Inject] private SignalBus _signalBus;
        [Inject] private EconomyConfig _economyConfig;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _signalBus.Fire(new CoinCollectedSignal { Amount = _economyConfig.CoinValue });
                
                // Прячем монетку
                gameObject.SetActive(false); 
            }
        }
    }
}