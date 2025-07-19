using UnityEngine;
using UnityEngine.InputSystem;


public class ShipController : MonoBehaviour, IDamageable
{
    public int teamId;
    // Ссылки на ключевые компоненты-менеджеры
    // [SerializeField] private HealthController healthController;
    [SerializeField] private ShieldSystem shieldSystem;
    [SerializeField] private WeaponSystem weaponSystem;
    [SerializeField] private MovementSystem movementSystem;
    [SerializeField] private GeneratorsSystem generatorsSystem;
    [SerializeField] private HealthSystem healthSystem;

    public ShipConfiguration shipConfiguration;


    void Start()
    {
        SetLayerRecursively(gameObject, LayerMask.NameToLayer("Team" + teamId + "Ship"));
    }

    void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }


    void Update()
    {
    }

    public void TakeDamage(float amount)
    {
        // 1. Сначала урон пытается обработать менеджер щитов
        float damageLeft = shieldSystem.ProcessDamage(amount);

        // 2. Если после щитов урон остался, он идет в здоровье
        if (damageLeft > 0)
        {
            Debug.Log("PlayerShip took damage: " + damageLeft);
            healthSystem.ApplyDamage(damageLeft);
        }
    }
}