using FlappyBird.Core.Signals;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;


namespace FlappyBird.UI.GameOver
{
    public class GameOverView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private Button _retryButton;
        [SerializeField] private Button _menuButton;
        
        private const string SceneName = "MainMenu";
        
        private SignalBus _signalBus;

        [Inject]
        private void Construct(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }
        
        private void Awake()
        {
            _panel.SetActive(false);
            _retryButton.onClick.AddListener(OnRetryClicked);
            _menuButton.onClick.AddListener(OnMenuClicked);
        }

        private void Start()
        {
            _signalBus.Subscribe<PlayerDiedSignal>(OnPlayerDied);
        }

        private void OnDestroy()
        {
            _signalBus.TryUnsubscribe<PlayerDiedSignal>(OnPlayerDied);
        }
        
        private void OnPlayerDied()
        {
            _panel.SetActive(true);
        }

        private void OnRetryClicked()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void OnMenuClicked()
        {
            SceneManager.LoadScene(SceneName);
        }
    }
}