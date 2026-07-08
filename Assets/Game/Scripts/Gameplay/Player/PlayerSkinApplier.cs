using FlappyBird.Core.Shop;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Player
{
    public class PlayerSkinApplier : MonoBehaviour
    {
        [Inject] private IShopService _shopService;

        [SerializeField] private Transform _visualContainer;

        private void Start()
        {
            ApplyCurrentSkin();
        }

        private void ApplyCurrentSkin()
        {
            var skinDef = _shopService.GetSelectedSkin();
            
            if (skinDef != null && !string.IsNullOrEmpty(skinDef.PrefabKey))
            {
                GameObject skinVisualPrefab = Resources.Load<GameObject>(skinDef.PrefabKey);
                
                if (skinVisualPrefab != null)
                {
                    foreach (Transform child in _visualContainer)
                    {
                        Destroy(child.gameObject);
                    }
                    var instance = Instantiate(skinVisualPrefab, _visualContainer);
                    
                    instance.transform.localPosition = Vector3.zero;

                    var controller = GetComponent<PlayerController>();
                    if (controller != null)
                    {
                        controller.UpdateAnimator(instance.GetComponentInChildren<Animator>());
                    }
                }
            }
        }
    }
}
