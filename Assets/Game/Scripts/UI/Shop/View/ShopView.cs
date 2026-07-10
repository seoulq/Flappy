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

        private ShopViewModel _viewModel;

        [Inject]
        private void Construct(ShopViewModel viewModel)
        {
            _viewModel = viewModel;
        }
        
        private readonly List<ShopItemView> _itemViews = new();

        private void Awake()
        {
            _backButton.onClick.AddListener(OnBackClicked);
        }

        private void Start()
        {
            _viewModel.Balance.Changed += OnBalanceChanged;
            _balanceText.text = _viewModel.Balance.Value.ToString();
            
            foreach (var itemViewModel in _viewModel.Items)
            {
                var itemView = Instantiate(_itemPrefab, _itemsContainer);
                itemView.Bind(
                    itemViewModel, 
                    onPurchase: () => _viewModel.OnPurchaseClicked(itemViewModel.SkinId),
                    onSelect: () => _viewModel.OnSelectClicked(itemViewModel.SkinId)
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