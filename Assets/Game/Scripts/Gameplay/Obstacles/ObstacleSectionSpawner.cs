using System.Collections.Generic;
using FlappyBird.Core.Configs;
using FlappyBird.Gameplay.Collectables;
using FlappyBird.Gameplay.Player;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Obstacles
{
    public class ObstacleSectionSpawner : MonoBehaviour
    {
        private IPipeFactory _factory;
        private ObstacleConfig _config;
        private Camera _camera;
        private CoinFactory _coinFactory;

        private Transform _playerTransform;
        private readonly Queue<Pipe> _activePipes = new();
        private readonly Queue<Coin> _activeCoins = new();

        private float _nextSpawnX;
        private bool _isSpawning;
        
        [Inject]
        public void Construct(PlayerController player, IPipeFactory factory, ObstacleConfig config, CoinFactory coinFactory, Camera camera)
        {
            _playerTransform = player.transform;
            _factory = factory;
            _config = config;
            _camera = camera;
            _coinFactory = coinFactory;
        }

        private void Start()
        {
            _nextSpawnX = GetRightCameraEdge() + _config.SpawnInterval;
            _isSpawning = true;
        }

        private void LateUpdate()
        {
            if (!_isSpawning) return;

            float playerX = _playerTransform.position.x;
            float cameraRightEdge = GetRightCameraEdge();
            
            while (cameraRightEdge >= _nextSpawnX)
            {
                SpawnPipe(_nextSpawnX);
                _nextSpawnX += _config.SpawnInterval;
            }

            DespawnPassedPipes(playerX);
            DespawnPassedCoins(playerX);
        }

        private float GetRightCameraEdge()
        {
            float distance = Mathf.Abs(_camera.transform.position.z);
            Vector3 rightWorld = _camera.ViewportToWorldPoint(new Vector3(1f, 0.5f, distance));
            return rightWorld.x;
        }
        
        private void SpawnPipe(float xPosition)
        {
            Pipe pipe = _factory.Create();

            float gapCenterY = Random.Range(_config.MinHeight, _config.MaxHeight);
            
            pipe.transform.position = new Vector3(xPosition, 0f, 0f);
            pipe.Configure(gapCenterY, _config.GapSize);

            if (Random.value > _config.CoinSpawnChance)
            {
                Coin coin = _coinFactory.Create();
                coin.transform.position = new Vector3(xPosition, gapCenterY, 0);
                _activeCoins.Enqueue(coin);
            }

            _activePipes.Enqueue(pipe);
        }

        private void DespawnPassedPipes(float playerX)
        {
            while (_activePipes.Count > 0)
            {
                Pipe oldestPipe = _activePipes.Peek();
                if (oldestPipe.transform.position.x < playerX - _config.DespawnDistanceBehind)
                {
                    _activePipes.Dequeue();
                    _factory.Recycle(oldestPipe);
                }
                else
                {
                    break;
                }
            }
        }

        private void DespawnPassedCoins(float playerX)
        {
            while (_activeCoins.Count > 0)
            {
                Coin oldestCoin = _activeCoins.Peek();

                if (oldestCoin.transform.position.x < playerX - _config.DespawnDistanceBehind)
                {
                    _activeCoins.Dequeue();
                    _coinFactory.Recycle(oldestCoin);
                }
                else
                {
                    break;
                }
            }
        }

        public void StartSpawning() 
        {
            _nextSpawnX = _playerTransform.position.x + _config.SpawnInterval;
            _isSpawning = true;
        }

        public void StopSpawning() => _isSpawning = false;
    }
}
