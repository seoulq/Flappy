using System.Collections.Generic;
using FlappyBird.UI.Shop.ViewModel;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using TMPro;

namespace FlappyBird.UI.Shop.View
{
    public class ShopView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _balanceText;
        [SerializeField] private Transform _itemsContainer;
        [SerializeField] private ShopItemView _itemPrefab;
        [SerializeField] private Button _backButton;
        [SerializeField] private GameObject _mainMenuPanel;

        [Inject] private ShopViewModel _viewModel;
        
        private readonly List<ShopItemView> _itemViews = new();

        private void Awake()
        {
            _backButton.onClick.AddListener(OnBackClicked);
        }

        private void Start()
        {
            _viewModel.Balance.Changed += OnBalanceChanged;
            _balanceText.text = _viewModel.Balance.Value.ToString();
            
            foreach (var itemVm in _viewModel.Items)
            {
                var itemView = Instantiate(_itemPrefab, _itemsContainer);
                itemView.Bind(
                    itemVm, 
                    onPurchase: () => _viewModel.OnPurchaseClicked(itemVm.SkinId),
                    onSelect: () => _viewModel.OnSelectClicked(itemVm.SkinId)
                    );
                _itemViews.Add(itemView);
            }
        }

        private void OnBalanceChanged(int balance)
        {
            _balanceText.text = balance.ToString();
        }

        private void OnBackClicked()
        {
            _mainMenuPanel.SetActive(true);
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            _viewModel.Balance.Changed -= OnBalanceChanged;
        }
    }
}