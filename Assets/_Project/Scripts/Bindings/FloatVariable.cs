using System;
using UnityEngine;


[CreateAssetMenu(menuName = "Float Variable")]
public class FloatVariable : ScriptableObject
{
    [SerializeField] private float _value;

    public event Action<float> OnValueChanged;

    public void SetValue(float value)
    {
        _value = value;
        OnValueChanged?.Invoke(_value);
    }

    public float GetValue()
    {
        return _value;
    }

}