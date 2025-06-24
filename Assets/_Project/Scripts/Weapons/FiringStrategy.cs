using UnityEngine;

public abstract class FiringStrategy : ScriptableObject
{
    public abstract void Fire(Transform firePoint, LayerMask layerMask);
}
