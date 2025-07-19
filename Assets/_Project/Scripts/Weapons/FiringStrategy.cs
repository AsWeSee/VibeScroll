using UnityEngine;

public abstract class FiringStrategy : ScriptableObject
{
    public abstract void Fire(GameObject projectilePrefab, Transform firePoint, int teamId, WeaponData weaponData);
}
