using UnityEngine;

public class BeamProjectile : MonoBehaviour
{
    public int teamId;
    public LaserWeaponData _weaponData;
    [SerializeField] private float beamDurationLeft;
    public void Initialize(LaserWeaponData weaponData, int teamId)
    {
        this.teamId = teamId;
        this._weaponData = weaponData;
        beamDurationLeft = weaponData.beamDuration;
        Debug.Log("Beam initialized with duration: " + weaponData.beamDuration);
    }

    void Update()
    {
        beamDurationLeft -= Time.deltaTime;
        if (beamDurationLeft <= 0)
        {
            Debug.Log("Beam destroyed with duration: " + _weaponData.beamDuration);
            Destroy(gameObject);
        }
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
