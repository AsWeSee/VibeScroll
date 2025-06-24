

using UnityEngine;

public class ShieldModule : MonoBehaviour
{
    public ShieldData shieldData;
    public float currentShield;

    private void Start()
    {
        currentShield = shieldData.maxCapacity;
    }
}