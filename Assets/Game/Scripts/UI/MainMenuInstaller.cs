using FlappyBird.UI.Shop.View;
using FlappyBird.UI.Shop.ViewModel;
using Zenject;

namespace FlappyBird.UI
{
    public class MenuInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<ShopViewModel>().AsSingle().NonLazy();
            
            Container.Bind<ShopView>()
                .FromComponentInHierarchy(includeInactive: true)
                .AsSingle()
                .NonLazy();
        }
    }
}