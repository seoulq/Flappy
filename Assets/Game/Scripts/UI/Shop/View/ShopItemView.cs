using System;
using FlappyBird.UI.Shop.ViewModel;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace FlappyBird.UI.Shop.View
{
    public class ShopItemView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _costText;
        [SerializeField] private Button _purchaseButton;
        [SerializeField] private Image _skinIcon;
        
        private ShopItemViewModel _viewModel;
        private Action _onPurchase;
        private Action _onSelect;

        public void Bind(ShopItemViewModel viewModel, Action onPurchase, Action onSelect)
        {
            _viewModel = viewModel;
            _onPurchase = onPurchase;
            _onSelect = onSelect;
            
            _nameText.text = viewModel.DisplayName;
            _costText.text = viewModel.Cost.ToString();

            if (!string.IsNullOrEmpty(viewModel.IconKey))
            {
                var sprite = Resources.Load<Sprite>(viewModel.IconKey);
                if (sprite != null) _skinIcon.sprite = sprite;
            }
            
            viewModel.IsPurchased.Changed += OnPurchasedChanged;
            viewModel.IsSelected.Changed += OnSelectedChanged;
            
            _purchaseButton.onClick.AddListener(OnPurchaseClicked);

            OnPurchasedChanged(viewModel.IsPurchased.Value);
            OnSelectedChanged(viewModel.IsSelected.Value);
        }

        private void OnSelectClicked()
        {
            _onSelect?.Invoke();
        }

        private void OnPurchaseClicked()
        {
            _onPurchase?.Invoke();
        }
     
        private void OnPurchasedChanged(bool purchased)
        {
            if (purchased)
            {
                _costText.gameObject.SetActive(false);

                _purchaseButton.GetComponentInChildren<TextMeshProUGUI>().text = "SELECT";

                _purchaseButton.onClick.RemoveAllListeners();
                _purchaseButton.onClick.AddListener(OnSelectClicked);
            }
            else
            {
                _costText.gameObject.SetActive(true);

                _purchaseButton.GetComponentInChildren<TextMeshProUGUI>().text = "BUY";

                _purchaseButton.onClick.RemoveAllListeners();
                _purchaseButton.onClick.AddListener(OnPurchaseClicked);
            }
        }
        
        private void OnSelectedChanged(bool selected)
        {
         
        }

         private void OnDestroy()
        {
            if (_viewModel != null)
            {
                _viewModel.IsPurchased.Changed -= OnPurchasedChanged;
                _viewModel.IsSelected.Changed -= OnSelectedChanged;
            }
        }
}
}
