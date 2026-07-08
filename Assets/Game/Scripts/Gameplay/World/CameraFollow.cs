using FlappyBird.Gameplay.Player;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.World
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private float _offsetX = 2f;
        [SerializeField] private float _offsetY = 1f;
        [SerializeField] private float _smoothSpeed = 5f;

        private Transform _target;
        private float _fixedZ;

        private void Awake()
        {
            _fixedZ = transform.position.z;
        }

        [Inject]
        public void Construct(PlayerController player)
        {
            _target = player.transform;
        }

        private void LateUpdate()
        {
            if (_target == null) return;

            var targetPos = _target.position;
            var desiredPosition = new Vector3(
                targetPos.x + _offsetX,
                0,
                _fixedZ
            );

            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                _smoothSpeed * Time.deltaTime
            );
        }
    }
}
