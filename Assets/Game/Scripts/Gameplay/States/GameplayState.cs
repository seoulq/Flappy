using FlappyBird.Core.StateMachine;
using FlappyBird.Gameplay.Obstacles;
using FlappyBird.Gameplay.Player;
using FlappyBird.Gameplay.World;

namespace FlappyBird.Gameplay
{
    public class GameplayState : IGameState
    {
        private readonly PlayerController _player;
        private readonly ObstacleSectionSpawner _spawner;
        private readonly BackgroundScroller _scroller;

        public GameplayState(
            PlayerController player,
            ObstacleSectionSpawner spawner,
            BackgroundScroller scroller)
        {
            _player = player;
            _spawner = spawner;
            _scroller = scroller;
        }

        public void Enter()
        {
            _player.ActivateMovement();
            _spawner.StartSpawning();
            _scroller.StartScrolling();
        }

        public void Exit()
        {
            _spawner.StopSpawning();
            _scroller.StopScrolling();
        }
    }
}