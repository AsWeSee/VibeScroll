using UnityEngine;
using System.Collections.Generic;

public class WeaponSystem : MonoBehaviour
{
    public List<WeaponModule> weaponModules;

    public void Fire()
    {
        foreach (var weaponModule in weaponModules)
        {
            weaponModule.Fire();
        }
    }
}