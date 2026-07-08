using FlappyBird.Core.Configs;
using FlappyBird.Gameplay.Player;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.World
{
    public class BackgroundScroller : MonoBehaviour
    {
        [SerializeField] private ParallaxLayer _farLayer;
        [SerializeField] private ParallaxLayer _midLayer;
        [SerializeField] private ParallaxLayer _nearLayer;
        
        private float _farMultiplier;
        private float _midMultiplier;
        private float _nearMultiplier;

        private float _lastPlayerX;
        private bool _isScrolling;
        private Transform _playerTransform;

        [Inject]
        public void Construct(PlayerController player, BackgroundConfig config)
        {
            _playerTransform = player.transform;
            _farMultiplier = config.FarSpeedMultiplier;
            _midMultiplier = config.MidSpeedMultiplier;
            _nearMultiplier = config.NearSpeedMultiplier;
        }


        private void Start()
        {
            _farLayer.Initialize();
            _midLayer.Initialize();
            _nearLayer.Initialize();

            _lastPlayerX = _playerTransform.position.x;
            _isScrolling = true;
        }

        private void LateUpdate()
        {
            if (!_isScrolling) return;

            float currentX = _playerTransform.position.x;
            float playerDelta = currentX - _lastPlayerX;
            
            _farLayer.Scroll(playerDelta * _farMultiplier);
            _midLayer.Scroll(playerDelta * _midMultiplier);
            _nearLayer.Scroll(playerDelta * _nearMultiplier);

            _lastPlayerX = currentX;
        }

        public void StartScrolling() => _isScrolling = true;
        public void StopScrolling() => _isScrolling = false;
    }
}
