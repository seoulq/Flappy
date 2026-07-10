using System;
using FlappyBird.Core.Configs;
using UnityEngine;

namespace FlappyBird.Gameplay.Player
{
    public class PlayerMovement
    {
        private readonly float _gravity;
        private readonly float _jumpForce;
        private readonly float _forwardSpeed;

        private float _verticalVelocity;
        private float _positionX;
        private float _positionY;
        private float _minRotationAngle;
        private float _maxRotationAngle;
        private const float _angleModifier = 5f;
        
        public event Action<Vector2> PositionChanged;
        public event Action<float> RotationChanged;

        public bool IsActive { get; set; }

        public float ForwardSpeed => _forwardSpeed;
        
        public PlayerMovement(PlayerConfig config)
        {
            _gravity = config.Gravity;
            _jumpForce = config.JumpForce;
            _forwardSpeed = config.ForwardSpeed;
            _minRotationAngle = config.MinRotationAngle;
            _maxRotationAngle = config.MaxRotationAngle;
        }
        
        public void Reset(Vector2 startPosition)
        {
            _positionX = startPosition.x;
            _positionY = startPosition.y;
            _verticalVelocity = 0f;
            IsActive = false;
            PositionChanged?.Invoke(new Vector2(_positionX, _positionY));
            RotationChanged?.Invoke(0f);
        }

        public void Jump()
        {
            if (!IsActive) return;
            _verticalVelocity = _jumpForce;
        }
        
        public void Tick(float deltaTime)
        {
            if (!IsActive) return;
            
            _positionX += _forwardSpeed * deltaTime;
            
            _verticalVelocity += _gravity * deltaTime;
            _positionY += _verticalVelocity * deltaTime;

            PositionChanged?.Invoke(new Vector2(_positionX, _positionY));
            
            var tiltAngle = Mathf.Clamp(_verticalVelocity * _angleModifier, _minRotationAngle, _maxRotationAngle); 
            RotationChanged?.Invoke(tiltAngle);
        }
    }
}
