using UnityEngine;
using System.Collections.Generic;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    private Dictionary<GameObject, ObjectPool> pools = new Dictionary<GameObject, ObjectPool>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CreatePool(GameObject prefab, int initialSize, bool allowGrow = true)
    {
        if (!pools.ContainsKey(prefab))
        {
            pools[prefab] = new ObjectPool(prefab, initialSize, allowGrow);
        }
    }

    public GameObject SpawnObject(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.ContainsKey(prefab))
        {
            CreatePool(prefab, 10, true);
        }
        return pools[prefab].SpawnObject(position, rotation);
    }

    public void DespawnObject(GameObject obj)
    {
        if (pools.TryGetValue(obj, out ObjectPool pool))
        {
            pool.DespawnObject(obj);
        }
    }
}