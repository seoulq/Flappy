using FlappyBird.Core.Shop;

namespace FlappyBird.UI.Shop.ViewModel
{
    public class ShopItemViewModel
    {
        public string SkinId { get; }
        public string DisplayName { get; }
        public int Cost { get; }
        public BindableProperty<bool> IsPurchased { get; } = new();
        public BindableProperty<bool> IsSelected { get; } = new();
        public string IconKey { get; }
        
        public ShopItemViewModel(SkinDefinition definition)
        {
            SkinId = definition.Id;
            DisplayName = definition.Id;
            Cost = definition.Cost;
            IconKey = definition.IconKey;
        }
    }
}