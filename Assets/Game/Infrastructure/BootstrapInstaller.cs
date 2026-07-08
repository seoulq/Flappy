using FlappyBird.Core.Configs;
using FlappyBird.Core.Economy;
using FlappyBird.Core.Shop;
using FlappyBird.Core.Signals;
using FlappyBird.Core.StateMachine;
using FlappyBird.Infrastructure.Configs;
using UnityEngine;
using Zenject;

namespace FlappyBird.Infrastructure
{
    public class BootstrapInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            SignalBusInstaller.Install(Container);
            
            Container.DeclareSignal<ScoreChangedSignal>();
            Container.DeclareSignal<PlayerDiedSignal>();
            Container.DeclareSignal<CoinCollectedSignal>();
            
            Container.Bind<IConfigProvider>()
                .To<JsonConfigProvider>()
                .AsSingle();

            var configProvider = Container.Resolve<IConfigProvider>();
            var root = configProvider.LoadAll();

            Container.Bind<GameConfigRoot>()
                .FromInstance(root)
                .AsSingle();

            Container.Bind<PlayerConfig>()
                .FromInstance(root.Player)
                .AsSingle();

            Container.Bind<ObstacleConfig>()
                .FromInstance(root.Obstacles)
                .AsSingle();

            Container.Bind<BackgroundConfig>()
                .FromInstance(root.Background)
                .AsSingle();

            Container.Bind<EconomyConfig>()
                .FromInstance(root.Economy)
                .AsSingle();

            Container.Bind<ShopConfig>()
                .FromInstance(root.Shop)
                .AsSingle();

            Container.Bind<AdsConfig>()
                .FromInstance(root.Ads)
                .AsSingle();
            
            Container.BindInterfacesTo<CurrencyWallet>()
                .AsSingle()
                .WithArguments(root.Economy.DefaultBalance);
            
            Container.BindInterfacesTo<ShopService>()
                .AsSingle()
                .WithArguments(root.Shop.Skins);
        }
    }
}