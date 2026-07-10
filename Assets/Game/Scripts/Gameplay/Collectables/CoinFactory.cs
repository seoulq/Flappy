using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Collectables
{
    public class CoinFactory : MonoBehaviour , ICoinFactory
    {
        [SerializeField] private Coin _coinPrefab;
        
        private DiContainer _container;
        private readonly Queue<Coin> _pool = new();

        [Inject]
        public void Construct(DiContainer container)
        {
            _container = container;
        }
        
        public Coin Create()
        {
            Coin coin;
            if (_pool.Count > 0)
            {
                coin = _pool.Dequeue();
                coin.gameObject.SetActive(true);
            }
            else
            {
                coin = _container.InstantiatePrefabForComponent<Coin>(_coinPrefab, transform);
            }
            return coin;
        }

        public void Recycle(Coin coin)
        {
            coin.gameObject.SetActive(false);
            _pool.Enqueue(coin);
        }
    }
}