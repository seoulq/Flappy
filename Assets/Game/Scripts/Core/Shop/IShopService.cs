using System;
using System.Collections.Generic;

namespace FlappyBird.Core.Shop
{
    public interface IShopService
    {
        IReadOnlyList<SkinDefinition> AllSkins { get; }
        string SelectedSkinId { get; }
        event Action ShopChanged;
        bool IsPurchased(string skinId);
        bool TryPurchase(string skinId);
        void SelectSkin(string skinId);
        SkinDefinition GetSelectedSkin();
    }
}