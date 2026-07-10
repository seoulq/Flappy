using FlappyBird.Core.Shop;
using UnityEngine;

namespace FlappyBird.UI.Shop.ViewModel
{
    public class ShopItemViewModel
    {
        public string SkinId { get; }
        public string DisplayName { get; }
        public int Cost { get; }
        public BindableProperty<bool> IsPurchased { get; } = new();
        public BindableProperty<bool> IsSelected { get; } = new();
        public Sprite Icon { get; }
        
        public ShopItemViewModel(SkinDefinition definition, Sprite icon)
        {
            SkinId = definition.Id;
            DisplayName = definition.Id;
            Cost = definition.Cost;
            Icon = icon;
        }
    }
}