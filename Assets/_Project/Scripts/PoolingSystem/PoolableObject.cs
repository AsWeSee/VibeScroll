using UnityEngine;

public class PoolableObject : MonoBehaviour
{
    public ObjectPool ownerPool;

    public void ReturnToPool()
    {
        if (ownerPool != null)
        {
            ownerPool.DespawnObject(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }


}