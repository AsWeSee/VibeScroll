using UnityEngine;
using System.Collections.Generic;
using System;

public class WeaponSystem : MonoBehaviour
{
    public List<WeaponController> weaponModules;

    private ShipController shipController;


    private bool _isFiringRequested = false;

    void Awake()
    {
        shipController = GetComponent<ShipController>();
    }
    public void SetFiringState(bool isFiring)
    {
        _isFiringRequested = isFiring;

        Debug.Log("SetFiringState: " + isFiring);
        // Если мы только что НАЧАЛИ стрелять, делаем первый выстрел немедленно,
        // не дожидаясь таймера. Это дает лучшую отзывчивость.
        if (isFiring)
        {
            TryFire();
        }
    }

    void Update()
    {
        if (_isFiringRequested)
        {
            TryFire();
        }
    }
    public void TryFire()
    {
        foreach (var weaponModule in weaponModules)
        {
            weaponModule.TryFire(shipController.teamId);
        }
    }

    public void AddModule(WeaponController module)
    {
        weaponModules.Add(module);
    }

    public void ClearModules()
    {
        weaponModules.Clear();
    }
}