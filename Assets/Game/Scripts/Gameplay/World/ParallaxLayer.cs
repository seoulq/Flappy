using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.World
{
    public class ParallaxLayer : MonoBehaviour
    {
        [SerializeField] private Transform _spriteA;
        [SerializeField] private Transform _spriteB;
        
        private Camera _camera;
        
        private float _spriteWidth;
        private float _spriteZ;

        [Inject]
        private void Construct(Camera camera)
        {
            _camera = camera;
        }
        
        public void Initialize()
        {
            var sr = _spriteA.GetComponent<SpriteRenderer>();
            _spriteWidth = sr.bounds.size.x;
            _spriteZ = _spriteA.position.z;
        }

        public void Scroll(float deltaOffset)
        {
            _spriteA.position += Vector3.left * deltaOffset;
            _spriteB.position += Vector3.left * deltaOffset;

            float leftEdge = GetLeftCameraEdge();
            
            if (_spriteA.position.x + _spriteWidth / 2f < leftEdge)
                _spriteA.position = new Vector3(
                    _spriteB.position.x + _spriteWidth,
                    _spriteA.position.y, _spriteA.position.z);
            
            if (_spriteB.position.x + _spriteWidth / 2f < leftEdge)
                _spriteB.position = new Vector3(
                    _spriteA.position.x + _spriteWidth,
                    _spriteB.position.y, _spriteB.position.z);
                    
        }

        private float GetLeftCameraEdge()
        {
            var cam = _camera;
            float distance = Mathf.Abs(cam.transform.position.z - _spriteZ);
            Vector3 leftWorld = cam.ViewportToWorldPoint(
                new Vector3(0f, 0.5f, distance));
            return leftWorld.x;
        }
    }
}