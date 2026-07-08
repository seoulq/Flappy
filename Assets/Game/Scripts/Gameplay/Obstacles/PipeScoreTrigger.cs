using FlappyBird.Core.Signals;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Obstacles
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class PipeScoreTrigger : MonoBehaviour
    {
        [Inject] private SignalBus _signalBus;
        
        private bool _scored;

        public void Reset()
        {
            _scored = false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_scored) return;
            if (!other.CompareTag("Player")) return;

            _scored = true;
            
            _signalBus.Fire<ScoreChangedSignal>();
        }
    }
}