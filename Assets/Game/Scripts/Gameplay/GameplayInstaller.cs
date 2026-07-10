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
        [SerializeField] private CoinFactory _coinFactory;
        
        public override void InstallBindings()
        {   
            Container.Bind<Camera>()
                .FromComponentInHierarchy()
                .AsSingle();
            
            Container.Bind<PlayerMovement>()
                .AsSingle();

            Container.Bind<PlayerController>()
                .FromComponentInNewPrefab(_playerPrefab)
                .AsSingle()
                .NonLazy();

            Container.Bind<PlayerSkinLoader>()
                .FromComponentInHierarchy()
                .AsSingle();
            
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

            Container.Bind<ObstacleSectionSpawner>()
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

            Container.BindInterfacesAndSelfTo<CoinFactory>()
                .FromComponentOn(_coinFactory.gameObject)
                .AsSingle();
        }
    }
}
