using FlappyBird.Core.Economy;
using FlappyBird.Core.Signals;
using UnityEngine;
using Zenject;
using TMPro;

namespace FlappyBird.UI.Hud
{
    public class ScoreView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private TextMeshProUGUI _currencyText;
        
        private ICurrencyWallet _wallet;
        private SignalBus _signalBus;
        
        private int _score;

        [Inject]
        private void Construct(SignalBus signalBus, ICurrencyWallet wallet)
        {
            _signalBus = signalBus;
            _wallet = wallet;
        }
        private void Start()
        {
            _score = 0;
            UpdateText();
        }

        private void OnEnable()
        {
            _signalBus.Subscribe<CoinCollectedSignal>(OnCoinCollected);
            _signalBus.Subscribe<ScoreChangedSignal>(OnScoreChanged);
        }

        private void OnDisable()
        {
            _signalBus.Unsubscribe<CoinCollectedSignal>(OnCoinCollected);
            _signalBus.Unsubscribe<ScoreChangedSignal>(OnScoreChanged);
        }

        private void OnScoreChanged()
        {
            _score++;
            UpdateText();
        }
        
        private void OnCoinCollected()
        {
            UpdateText();
        }

        private void UpdateText()
        {
            _currencyText.text = _wallet.Balance.ToString();
            _scoreText.text = _score.ToString();
        }
    }
}