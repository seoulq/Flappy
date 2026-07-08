using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Obstacles
{
    public class PipeFactory : MonoBehaviour, IPipeFactory
    {
        [SerializeField] private Pipe _pipePrefab;
        
        private DiContainer _container;
        private readonly Queue<Pipe> _pool = new();

        [Inject]
        public void Construct(DiContainer container)
        {
            _container = container;
        }
        
        public Pipe Create()
        {
            Pipe pipe;
            if (_pool.Count > 0)
            {
                pipe = _pool.Dequeue();
                pipe.gameObject.SetActive(true);
            }
            else
            {
                pipe = _container.InstantiatePrefabForComponent<Pipe>(_pipePrefab, transform);
            }
            return pipe;
        }

        public void Recycle(Pipe pipe)
        {
            pipe.gameObject.SetActive(false);
            _pool.Enqueue(pipe);
        }
    }
}