

using UnityEngine;

public class WeaponModule : MonoBehaviour
{
    public WeaponData weaponData;
    public Transform firePoint;
    public FiringStrategy firingStrategy;

    private float cooldownTimer = 0f;

    public void Fire()
    {
        if (cooldownTimer <= 0f)
        {
            firingStrategy.Fire(firePoint, weaponData.laserLayerMask);
        }
    }
}