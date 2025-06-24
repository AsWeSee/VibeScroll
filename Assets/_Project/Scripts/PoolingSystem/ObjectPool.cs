using UnityEngine;
using System.Collections.Generic;

public class ObjectPool
{
    public GameObject prefab;
    private Queue<GameObject> availableObjects = new Queue<GameObject>();
    private bool allowGrow = true;


    public ObjectPool(GameObject prefab, int initialSize, bool allowGrow = true)
    {
        this.prefab = prefab;
        this.allowGrow = allowGrow;

        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = CreateObject(Vector3.zero, Quaternion.identity);
            availableObjects.Enqueue(obj);
        }
    }
    public GameObject SpawnObject(Vector3 position, Quaternion rotation)
    {
        if (availableObjects.Count > 0)
        {
            GameObject obj = availableObjects.Dequeue();
            obj.SetActive(true);
            obj.transform.position = position;
            obj.transform.rotation = rotation;
            return obj;
        }
        if (allowGrow)
        {
            GameObject obj = CreateObject(position, rotation);
            return obj;
        }
        return null;
    }

    private GameObject CreateObject(Vector3 position, Quaternion rotation)
    {
        GameObject obj = Object.Instantiate(prefab);
        obj.SetActive(true);
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        PoolableObject poolable = obj.AddComponent<PoolableObject>();
        poolable.ownerPool = this;
        return obj;
    }

    public void DespawnObject(GameObject obj)
    {
        obj.SetActive(false);
        availableObjects.Enqueue(obj);
    }
}