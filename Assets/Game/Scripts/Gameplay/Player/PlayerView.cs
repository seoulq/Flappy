using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Player
{
    public class PlayerView : MonoBehaviour
    {
        private PlayerMovement _movement;

        [Inject]
        private void Construct(PlayerMovement movement)
        {
            _movement = movement;
        }

        private void OnEnable()
        {
            _movement.PositionChanged += OnPositionChanged;
            _movement.RotationChanged += OnRotationChanged;
        }

        private void OnDisable()
        {
            _movement.PositionChanged -= OnPositionChanged;
            _movement.RotationChanged -= OnRotationChanged;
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