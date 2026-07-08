using FlappyBird.Core.Signals;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Obstacles
{
    [RequireComponent(typeof(Collider2D))]
    public class PipeDeathTrigger : MonoBehaviour
    {
        [Inject] private SignalBus _signalBus;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _signalBus?.Fire<PlayerDiedSignal>();
        }
    }
}