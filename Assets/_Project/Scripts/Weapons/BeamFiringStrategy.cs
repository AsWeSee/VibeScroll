using UnityEngine;

[CreateAssetMenu(fileName = "BeamFiringStrategy", menuName = "Weapons/Firing Strategies/Beam")]
public class BeamFiringStrategy : FiringStrategy
{

    public override void Fire(GameObject projectilePrefab, Transform firePoint, int teamId, WeaponData weaponData)
    {
        GameObject projectile = Instantiate(projectilePrefab, firePoint);
        BeamProjectile beamProjectile = projectile.AddComponent<BeamProjectile>();
        projectile.transform.localPosition = Vector3.zero;
        projectile.transform.localRotation = Quaternion.identity;
        projectile.layer = LayerMask.NameToLayer("Team" + teamId + "Projectile");

        LaserWeaponData laserWeaponData = weaponData as LaserWeaponData;
        beamProjectile.Initialize(laserWeaponData, teamId);


    }
}
