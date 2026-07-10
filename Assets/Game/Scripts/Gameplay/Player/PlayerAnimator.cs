using System;
using FlappyBird.Core.Signals;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Player
{
    public class PlayerAnimator : MonoBehaviour
    {
        private Animator _animator;
        private SignalBus _signalBus;
        
        private static readonly int IsDeadHash = Animator.StringToHash("isDead");
        
        [Inject]
        private void Construct(SignalBus signalBus)
        {
            _signalBus =  signalBus;
        }

        private void OnEnable()
        {
            _signalBus.Subscribe<PlayerDiedSignal>(OnPlayerDied);
        }

        private void OnDisable()
        {
            _signalBus.Unsubscribe<PlayerDiedSignal>(OnPlayerDied);
        }
            
        private void OnPlayerDied()
        {
            _animator.SetBool(IsDeadHash, true);
        }
        
        public void SetAnimator(Animator newAnimator)
        {
            _animator = newAnimator;
        }
        
    }
}