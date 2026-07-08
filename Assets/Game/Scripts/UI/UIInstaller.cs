using FlappyBird.UI.GameOver;
using FlappyBird.UI.Hud;
using FlappyBird.UI.Shop.ViewModel;
using Zenject;

namespace FlappyBird.UI
{
    public class UIInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<ShopViewModel>()
                .AsSingle()
                .NonLazy();
            
            Container.Bind<ScoreView>()
                .FromComponentInHierarchy()
                .AsSingle()
                .NonLazy();
            
            Container.Bind<GameOverView>()
                .FromComponentInHierarchy()
                .AsSingle()
                .NonLazy();
        }
    }
}