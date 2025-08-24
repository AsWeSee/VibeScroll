using UnityEngine;

public class st_AIShip : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float reload = 0.1f;
    [SerializeField] private float timeOfLastShot = 0f;

    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private Vector3 bulletSpawnOffset = new Vector3(0, 0.5f, 0);


    [SerializeField] private float movementSpeed = 1f;
    [SerializeField] private bool isFiring = true;

    [SerializeField] private Vector2 posChange = Vector2.left;
    [SerializeField] private float changeDirectionInSec = 1;
    [SerializeField] private float changeDirectionLastTime = 0;

    private void Update()
    {
        if (isFiring && Time.time > timeOfLastShot + reload)
        {
            timeOfLastShot = Time.time;
            SpawnBullet();
        }

        transform.Translate(posChange * movementSpeed * Time.deltaTime);
    }
    private void FixedUpdate()
    {

        if (Time.time > changeDirectionLastTime + changeDirectionInSec)
        {
            posChange *= -1;
            changeDirectionLastTime = Time.time;
        }

        // Vector3 curPos = transform.position;
        // curPos.x = curPos.x + posChange.x * movementSpeed;
        // curPos.y = curPos.y + posChange.y * movementSpeed;
        // transform.position = curPos;

    }


    private void SpawnBullet()
    {
        // Calculate spawn position
        Vector3 spawnPosition = transform.position + bulletSpawnOffset;

        // Instantiate bullet
        GameObject bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
        // bullet.layer = LayerMask.NameToLayer("Team2Projectile");
        // Add bullet behavior component
        st_BulletBehavior bulletBehavior = bullet.GetComponent<st_BulletBehavior>();
        // Initialize bullet with speed and direction
        bulletBehavior.Initialize(bulletSpeed, Vector3.down);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Debug.Log($"{gameObject.name} Collision {collision.gameObject.layer}");
        // Destroy(gameObject);
    }
}
