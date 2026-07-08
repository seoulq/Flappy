using FlappyBird.Core.StateMachine;
using FlappyBird.Gameplay.Obstacles;
using FlappyBird.Gameplay.World;

namespace FlappyBird.Gameplay
{
    public class GameOverState : IGameState
    {
        private readonly PipeSpawner _spawner;
        private readonly BackgroundScroller _scroller;

        public GameOverState(
            PipeSpawner spawner,
            BackgroundScroller scroller)
        {
            _spawner = spawner;
            _scroller = scroller;
        }

        public void Enter()
        {
            _spawner.StopSpawning();
            _scroller.StopScrolling();
        }

        public void Exit()
        {
            // Подготовка к рестарту
        }
    }
}