using FlappyBird.Core.Signals;
using FlappyBird.Gameplay.Player;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Obstacles
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class PipeScoreTrigger : MonoBehaviour
    {
        private SignalBus _signalBus;
        
        private bool _scored;

        [Inject]
        private void Construct(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }
        
        public void Reset()
        {
            _scored = false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_scored) return;
            if (!other.TryGetComponent(out PlayerTag player)) return;

            _scored = true;
            
            _signalBus.Fire<ScoreChangedSignal>();
        }
    }
}