

using UnityEngine;

public class WeaponController : MonoBehaviour
{
    public WeaponData weaponData;
    public Transform firePoint;

    private float _lastShotTime = 0f;

    public void Initialize(WeaponData weaponData)
    {
        this.weaponData = weaponData;
        _lastShotTime = -weaponData.cooldown;
        firePoint = GetComponent<FirePoint>().firePoint;
    }

    public void TryFire(int teamId)
    {
        if (Time.time >= _lastShotTime + weaponData.cooldown)
        {
            weaponData.Fire(firePoint, teamId);
            _lastShotTime = Time.time;
        }
    }
}