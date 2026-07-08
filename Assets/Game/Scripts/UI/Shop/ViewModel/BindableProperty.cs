using System;

namespace FlappyBird.UI.Shop.ViewModel
{
    public class BindableProperty<T>
    {
        private T _value;

        public T Value
        {
            get => _value;
            set
            {
                if (Equals(_value, value)) return;
                _value = value;
                Changed?.Invoke(_value);
            }
        }

        public event Action<T> Changed;

        public BindableProperty(T initialValue = default)
        {
            _value = initialValue;
        }
    }
}