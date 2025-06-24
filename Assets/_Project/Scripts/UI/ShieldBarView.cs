using UnityEngine;
using UnityEngine.UI;

public class ShieldBarView : MonoBehaviour
{

    [SerializeField] private Slider _shieldBar;
    [SerializeField] private FloatVariable _currentShieldValue;
    [SerializeField] private FloatVariable _maxShieldValue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _shieldBar.maxValue = _maxShieldValue.GetValue();
        _shieldBar.value = _currentShieldValue.GetValue();
        _currentShieldValue.OnValueChanged += UpdateView;
    }

    private void UpdateView(float value)
    {
        _shieldBar.value = value;
    }

    private void OnDisable()
    {
        _currentShieldValue.OnValueChanged -= UpdateView;
    }

    
}
