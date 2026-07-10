using UnityEngine;

namespace FlappyBird.Gameplay.Player
{
    public class PlayerSkinLoader : MonoBehaviour
    {
        [SerializeField] private Transform _visualContainer;

        public GameObject LoadAndInstantiateSkin(string prefabKey)
        {
            if (string.IsNullOrEmpty(prefabKey))
                return null;

            GameObject skinVisualPrefab = Resources.Load<GameObject>(prefabKey);
            
            if (skinVisualPrefab == null)
                return null;

            ClearContainer();
            
            var instance = Instantiate(skinVisualPrefab, _visualContainer);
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