using System;
using System.Collections.Generic;
using System.Linq;
using FlappyBird.Core.Economy;

namespace FlappyBird.Core.Shop
{
    public class ShopService : IShopService
    {
        private readonly List<SkinDefinition> _skins;
        private readonly ICurrencyWallet _wallet;
        private readonly HashSet<string> _purchased = new();
        private string _selectedSkinId;

        public IReadOnlyList<SkinDefinition> AllSkins => _skins;
        public string SelectedSkinId => _selectedSkinId;
        public event Action ShopChanged;

        public ShopService(List<SkinDefinition> skins, ICurrencyWallet wallet)
        {
            _skins = skins;
            _wallet = wallet;

            var defaultSkin = skins.FirstOrDefault(s => s.IsDefault);
            if (defaultSkin != null)
            {
                _purchased.Add(defaultSkin.Id);
                _selectedSkinId = defaultSkin.Id;
            }
        }

        public bool IsPurchased(string skinId) => _purchased.Contains(skinId);

        public bool TryPurchase(string skinId)
        {
            var skin = _skins.FirstOrDefault(s => s.Id == skinId);
            if (skin == null || _purchased.Contains(skinId)) return false;
            if (!_wallet.TrySpend(skin.Cost)) return false;
            
            _purchased.Add(skinId);
            ShopChanged?.Invoke();
            return true;
        }

        public void SelectSkin(string skinId)
        {
            if (!_purchased.Contains(skinId)) return;
            _selectedSkinId = skinId;
            ShopChanged?.Invoke();
        }

        public SkinDefinition GetSelectedSkin()
        {
            return _skins.FirstOrDefault(s => s.Id == _selectedSkinId);
        }
    }
}