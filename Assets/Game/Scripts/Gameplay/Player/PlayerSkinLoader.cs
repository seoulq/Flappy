using FlappyBird.Core.Shop;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Player
{
    public class PlayerSkinLoader : MonoBehaviour
    {
        [SerializeField] private Transform _visualContainer;
        
        private IInstantiator  _instantiator;

        [Inject]
        private void Construct(IInstantiator instantiator)
        {
            _instantiator = instantiator;
        }
        
        public GameObject LoadAndInstantiateSkin(string prefabKey)
        {
            if (string.IsNullOrEmpty(prefabKey))
                return null;

            GameObject skinVisualPrefab = Resources.Load<GameObject>(prefabKey);
            
            if (skinVisualPrefab == null)
                return null;

            ClearContainer();
            
            var instance = _instantiator.InstantiatePrefab(skinVisualPrefab, transform);
            instance.transform.localPosition = Vector3.zero;
            
            return instance;
        }

        private void ClearContainer()
        {
            foreach (Transform child in _visualContainer)
            {
                Destroy(child.gameObject);
            }
        }
    }
}