using FlappyBird.Core.Signals;
using FlappyBird.Core.StateMachine;
using FlappyBird.Gameplay.Collectables;
using FlappyBird.Gameplay.Obstacles;
using FlappyBird.Gameplay.Player;
using FlappyBird.Gameplay.World;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay
{
    public class GameplayInstaller : MonoInstaller
    {
        [SerializeField] private PlayerController _playerPrefab;
        [SerializeField] private PipeFactory _pipeFactory;
        [SerializeField] private Coin _coinPrefab;
        public override void InstallBindings()
        {
            Container.Bind<PlayerMovement>()
                .AsSingle();

            Container.Bind<PlayerController>()
                .FromComponentInNewPrefab(_playerPrefab)
                .AsSingle()
                .NonLazy();

            Container.Bind<CameraFollow>()
                .FromComponentInHierarchy()
                .AsSingle()
                .NonLazy();
            
            Container.Bind<BackgroundScroller>()
                .FromComponentInHierarchy()
                .AsSingle()
                .NonLazy();
            
            Container.BindInterfacesAndSelfTo<PipeFactory>()
                .FromComponentOn(_pipeFactory.gameObject)
                .AsSingle();

            Container.Bind<PipeSpawner>()
                .FromComponentInHierarchy()
                .AsSingle()
                .NonLazy();

            Container.Bind<GroundKiller>()
                .FromComponentInHierarchy()
                .AsSingle()
                .NonLazy();
            
            Container.Bind<IGameState>().To<GameplayState>().AsSingle();
            Container.Bind<IGameState>().To<GameOverState>().AsSingle();
            
            Container.Bind<GameStateMachine>()
                .AsSingle()
                .NonLazy();
            
            Container.BindInterfacesTo<GameFlowController>()
                .AsSingle()
                .NonLazy();

            Container.BindFactory<Coin, CoinFactory>()
                .FromComponentInNewPrefab(_coinPrefab);
        }
    }
}
