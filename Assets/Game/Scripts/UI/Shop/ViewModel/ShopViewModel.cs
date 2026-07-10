using System;
using System.Collections.Generic;
using FlappyBird.Core.Economy;
using FlappyBird.Core.Shop;
using UnityEngine;

namespace FlappyBird.UI.Shop.ViewModel
{
    public class ShopViewModel : IDisposable
    {
        private readonly IShopService _shopService;
        private readonly ICurrencyWallet _wallet;
        private readonly List<ShopItemViewModel> _items = new();

        public BindableProperty<int> Balance { get; } = new();
        public IReadOnlyList<ShopItemViewModel> Items => _items;

        public ShopViewModel(IShopService shopService, ICurrencyWallet wallet)
        {
            _shopService = shopService;
            _wallet = wallet;

            foreach (var skin in shopService.AllSkins)
            {
                Sprite iconSprite = null;
                if (!string.IsNullOrEmpty(skin.IconKey))
                {
                    iconSprite = Resources.Load<Sprite>(skin.IconKey);
                }
                var item = new ShopItemViewModel(skin, iconSprite);
                item.IsPurchased.Value = shopService.IsPurchased(skin.Id);
                item.IsSelected.Value = shopService.SelectedSkinId == skin.Id;
                _items.Add(item);
            }

            Balance.Value = wallet.Balance;
            
            wallet.BalanceChanged += OnBalanceChanged;
            shopService.ShopChanged += OnShopChanged;
        }

        public void OnPurchaseClicked(string skinId)
        {
            _shopService.TryPurchase(skinId);
        }
        
        public void OnSelectClicked(string skinId)
        {
            _shopService.SelectSkin(skinId);
        }

        private void OnBalanceChanged(int newBalance)
        {
            Balance.Value = newBalance;
        }

        private void OnShopChanged()
        {
            RefreshItems();
        }

        private void RefreshItems()
        {
            foreach (var item in _items)
            {
                item.IsPurchased.Value = _shopService.IsPurchased(item.SkinId);
                item.IsSelected.Value = _shopService.SelectedSkinId == item.SkinId;
            }
        }

        public void Dispose()
        {
            _wallet.BalanceChanged -= OnBalanceChanged;
            _shopService.ShopChanged -= OnShopChanged;
        }
    }
}
