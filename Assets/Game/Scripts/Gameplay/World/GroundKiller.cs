using FlappyBird.Core.Signals;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.World
{
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class GroundKiller : MonoBehaviour
    {
        private SignalBus _signalBus;

        [Inject]
        public void Construct(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _signalBus.Fire<PlayerDiedSignal>();
        }
    }
}