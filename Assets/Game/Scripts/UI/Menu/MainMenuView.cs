using FlappyBird.Core.StateMachine;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace FlappyBird.UI.Menu
{
    public class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _shopButton;
        [SerializeField] private GameObject _shopPanel;

        private void Awake()
        {
            _playButton.onClick.AddListener(OnPlayClicked);
            _shopButton.onClick.AddListener(OnShopClicked);
        }

        private void OnPlayClicked()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
        }

        private void OnShopClicked()
        {
            _shopPanel.SetActive(true);
            gameObject.SetActive(false);
        }
    }
}