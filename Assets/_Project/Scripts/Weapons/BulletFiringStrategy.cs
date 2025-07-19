using UnityEngine;

[CreateAssetMenu(fileName = "BulletFiringStrategy", menuName = "Weapons/Firing Strategies/Bullet")]
public class BulletFiringStrategy : FiringStrategy
{
    public int projectileCount = 1;
    public float spreadAngle = 0f;

    public override void Fire(GameObject projectilePrefab, Transform firePoint, int teamId, WeaponData weaponData)
    {
        for (int i = 0; i < projectileCount; i++)
        {
            // float angle = spreadAngle * i / (projectileCount - 1) - spreadAngle / 2;
            // float angleRad = angle * Mathf.Deg2Rad;

            GameObject projectile = Instantiate(projectilePrefab);
            projectile.transform.position = firePoint.position;
            projectile.transform.rotation = firePoint.rotation;
            projectile.layer = LayerMask.NameToLayer("Team" + teamId + "Projectile");

            BulletProjectile bulletProjectile = projectile.AddComponent<BulletProjectile>();
            bulletProjectile.Initialize(weaponData, teamId);

        }
    }
}