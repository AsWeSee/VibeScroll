using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileFiringStrategy", menuName = "Weapons/Firing Strategies/Projectile")]
public class ProjectileFiringStrategy : FiringStrategy
{
    public GameObject projectilePrefab;
    public int projectileCount = 1;
    public float spreadAngle = 0f;

    public override void Fire(Transform firePoint, LayerMask layerMask)
    {
        for (int i = 0; i < projectileCount; i++)
        {
            float angle = spreadAngle * i / (projectileCount - 1) - spreadAngle / 2;
            float angleRad = angle * Mathf.Deg2Rad;

        }
    }
}