using FlappyBird.Core.Signals;
using FlappyBird.Gameplay.Player;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Obstacles
{
    [RequireComponent(typeof(Collider2D))]
    public class PipeDeathTrigger : MonoBehaviour
    {
        private SignalBus _signalBus;

        [Inject]
        private void Construct(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out PlayerTag player)) return;
            _signalBus?.Fire<PlayerDiedSignal>();
        }
    }
}