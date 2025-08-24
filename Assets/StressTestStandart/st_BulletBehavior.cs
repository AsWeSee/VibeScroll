using UnityEngine;

public class st_BulletBehavior : MonoBehaviour
{
    public static int counter = 0;
    private float speed;
    private Vector3 direction;
    private Camera mainCamera;

    public void Initialize(float bulletSpeed, Vector3 bulletDirection)
    {
        speed = bulletSpeed;
        direction = bulletDirection.normalized;
        mainCamera = Camera.main;
        counter += 1;
    }

    void Update()
    {
        // Move bullet
        transform.Translate(direction * speed * Time.deltaTime);

        // Check if bullet is off screen
        if (IsOffScreen())
        {
            counter -= 1;
            Destroy(gameObject);
        }
    }

    private bool IsOffScreen()
    {
        if (mainCamera == null) return false;

        Vector3 screenPoint = mainCamera.WorldToViewportPoint(transform.position);

        // Check if bullet is outside viewport bounds
        return screenPoint.y > 1.1f || screenPoint.y < -0.1f ||
               screenPoint.x > 1.1f || screenPoint.x < -0.1f;
    }

    void OnCollisionEnter(Collision collision)
    {

        // Debug.Log($"{gameObject.name} Collision {collision.gameObject.layer}");
        counter -= 1;
        Destroy(gameObject);
    }

}
