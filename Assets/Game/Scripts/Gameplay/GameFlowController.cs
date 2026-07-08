using FlappyBird.Core.Signals;
using FlappyBird.Core.StateMachine;
using Zenject;

namespace FlappyBird.Gameplay
{
    public class GameFlowController : IInitializable, ILateDisposable
    {
        private readonly SignalBus _signalBus;
        private readonly GameStateMachine _stateMachine;
    
        
        public GameFlowController(SignalBus signalBus, GameStateMachine stateMachine)
        {
            _signalBus = signalBus;
            _stateMachine = stateMachine;
        }

        public void Initialize()
        {
            _signalBus.Subscribe<PlayerDiedSignal>(OnPlayerDied);
            _stateMachine.Enter<GameplayState>();
        }

        public void LateDispose()
        {
            _signalBus.Unsubscribe<PlayerDiedSignal>(OnPlayerDied);
        }

        private void OnPlayerDied()
        {
            _stateMachine.Enter<GameOverState>();
        }
    }
}