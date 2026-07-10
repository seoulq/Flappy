using System;
using FlappyBird.Core.Signals;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Player
{
    public class PlayerInput : MonoBehaviour
    {
        private PlayerMovement _movement;
        private SignalBus _signalBus;
        
        private bool _isDead;
        
        
        [Inject]
        private void Construct(PlayerMovement movement, SignalBus signalBus)
        {
            _movement = movement;
            _signalBus = signalBus;
        }

        private void Awake()
        {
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
            
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
                _movement.Jump();
        }

        private void OnPlayerDied()
        {
            _isDead = true;
        }
        
    }
}