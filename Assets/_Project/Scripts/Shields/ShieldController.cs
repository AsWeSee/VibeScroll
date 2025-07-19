using UnityEngine;


public class ShieldController : MonoBehaviour
{
    [SerializeField] private ShieldData shieldData;
    private float currentCapacity;

    public void Initialize(ShieldData shieldData)
    {
        this.shieldData = shieldData;
    }

    void Start()
    {
        currentCapacity = shieldData.maxCapacity;
    }

    // Возвращает урон, который НЕ был поглощен
    public float AbsorbDamage(float damage)
    {
        if (currentCapacity <= 0) return damage;

        float absorbed = Mathf.Min(currentCapacity, damage);
        currentCapacity -= absorbed;
        return damage - absorbed;
    }

    // Возвращает ИЗБЫТОЧНУЮ энергию, которую не смог принять
    public float Regenerate(float deltaTime, float incomingCharge)
    {
        float maxRegenPossible = shieldData.maxCapacity - currentCapacity;
        if (maxRegenPossible <= 0) return incomingCharge; // Этот щит уже полон, передаем весь входящий заряд дальше

        float selfRegen = shieldData.regenRate * deltaTime;
        float totalChargeAvailable = selfRegen + incomingCharge;

        float actualRegen = Mathf.Min(maxRegenPossible, totalChargeAvailable);
        currentCapacity += actualRegen;

        float excessCharge = totalChargeAvailable - actualRegen;
        return excessCharge;
    }
}