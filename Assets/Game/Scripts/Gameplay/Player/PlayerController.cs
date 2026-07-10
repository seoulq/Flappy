using System;
using FlappyBird.Core.Signals;
using UnityEngine;
using Zenject;


namespace FlappyBird.Gameplay.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    
    public class PlayerController : MonoBehaviour
    {
        private SignalBus _signalBus;
        private PlayerMovement _movement;
        
        private Rigidbody2D _rigidbody;
        
        private bool _isDead;
        
        [Inject]
        private void Construct(PlayerMovement movement, SignalBus signalBus)
        {
            _movement = movement;
            _signalBus = signalBus;
        }
        
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _rigidbody.isKinematic = true;
            _isDead = false;
        }

        private void OnEnable()
        {
            _signalBus.Subscribe<PlayerDiedSignal>(OnPlayerDied);
        }

        private void OnDisable()
        {
            _signalBus.Unsubscribe<PlayerDiedSignal>(OnPlayerDied);
        }

        private void Update()
        {
            if (_isDead) return;
            
            _movement.Tick(Time.deltaTime);
        }
        
        private void OnPlayerDied()
        {
            _isDead = true;
            _movement.IsActive = false;
        }
        
        public void ActivateMovement()
        {
            _movement.IsActive = true;
        }
    }
}
