using Unity.VisualScripting;
using UnityEngine;

public class BulletProjectile : MonoBehaviour
{
    public int teamId;
    public WeaponData weaponData;

    public void Initialize(WeaponData weaponData, int teamId)
    {
        this.teamId = teamId;
        this.weaponData = weaponData;
        Debug.Log("Bullet initialized with speed: " + weaponData.projectileSpeed);
    }

    void Update()
    {
        transform.Translate(Vector3.up * weaponData.projectileSpeed * Time.deltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        ShipController colided = collision.gameObject.GetComponent<ShipController>();
        if (colided != null && colided.teamId != teamId)
        {
            Debug.Log("Bullet hit enemy");
            Destroy(gameObject);
        }
    }

    // if bullet exit screen, destroy it
    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Bullet"))
        {
            Destroy(gameObject);
        }
    }
}
