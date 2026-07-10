using UnityEngine;
using UnityEngine.UI;


namespace FlappyBird.UI.Menu
{
    public class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _shopButton;
        [SerializeField] private GameObject _shopPanel;
        
        private const string SceneName = "GameplayScene";
        
        private void Awake()
        {
            _playButton.onClick.AddListener(OnPlayClicked);
            _shopButton.onClick.AddListener(OnShopClicked);
        }

        private void OnPlayClicked()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(SceneName);
        }

        private void OnShopClicked()
        {
            _shopPanel.SetActive(true);
            gameObject.SetActive(false);
        }
    }
}