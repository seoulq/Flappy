using FlappyBird.Core.Shop;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Player
{
    public class PlayerSkinApplier : MonoBehaviour
    {
        private IShopService _shopService;
        private PlayerSkinLoader _skinLoader;
        
        [Inject]
        private void Construct(IShopService shopService, PlayerSkinLoader skinLoader)
        {
            _shopService = shopService;
            _skinLoader = skinLoader;
        }
        
        private void Start()
        {
            ApplyCurrentSkin();
        }

        private void ApplyCurrentSkin()
        {
            var skinDef = _shopService.GetSelectedSkin();
            
            if (skinDef == null)
                return;

            GameObject skinInstance = _skinLoader.LoadAndInstantiateSkin(skinDef.PrefabKey);

            if (skinInstance != null)
            {
                SetupAnimator(skinInstance);
            }
            
        }

        private void SetupAnimator(GameObject skinInstance)
        {
            var controller = GetComponent<PlayerAnimator>();
            if (controller != null)
            {
                controller.SetAnimator(skinInstance.GetComponentInChildren<Animator>());
            }
        }
    }
}
