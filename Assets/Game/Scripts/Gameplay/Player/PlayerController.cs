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
        [Inject] private PlayerMovement _movement;
        [Inject] private SignalBus _signalBus;
        
        private Rigidbody2D _rigidbody;
        private Animator _animator;
        private bool _isDead;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _rigidbody.isKinematic = true;
            _movement.IsActive = true;
            _isDead = false;
        }

        private void OnEnable()
        {
            _movement.PositionChanged += OnPositionChanged;
            _movement.RotationChanged += OnRotationChanged;
            _signalBus.Subscribe<PlayerDiedSignal>(OnPlayerDied);
        }

        private void OnDisable()
        {
            _movement.PositionChanged -= OnPositionChanged;
            _movement.RotationChanged -= OnRotationChanged;
            _signalBus.Unsubscribe<PlayerDiedSignal>(OnPlayerDied);
        }

        private void Update()
        {
            if (_isDead) return;
            
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
                _movement.Jump();
            
            _movement.Tick(Time.deltaTime);
        }

        public void UpdateAnimator(Animator newAnimator)
        {
            _animator = newAnimator;
        }
        private void OnPlayerDied()
        {
            _isDead = true;
            _movement.IsActive = false;
            _animator.SetBool("isDead", true);
        }

        public void ResetToPosition(Vector2 startPosition)
        {
            _isDead = false;
            _animator.SetBool("isDead", false);
            _movement.Reset(startPosition);
        }

        public void ActivateMovement()
        {
            _movement.IsActive = true;
        }

        private void OnPositionChanged(Vector2 position)
        {
            transform.position = new Vector3(position.x, position.y, 0f);
        }

        private void OnRotationChanged(float tiltAngle)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, tiltAngle);
        }
    }
}
