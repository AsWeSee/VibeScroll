using Client;
using UnityEngine;
using UnityEngine.InputSystem;

[SelectionBase]
public class st_PlayerShip : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float reload = 0.1f;
    [SerializeField] private float timeOfLastShot = 0f;

    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private Vector3 bulletSpawnOffset = new Vector3(0, 0.5f, 0);


    [SerializeField] private float movementSpeed = 1f;
    private InputSystem_Actions _inputActions;
    private Camera mainCamera;
    [SerializeField] private Vector2 posChange;
    [SerializeField] private bool isFiring = false;

    void Awake()
    {
        _inputActions = new InputSystem_Actions();

        // Подписываемся на события действия "Fire"
        _inputActions.Player.Fire.performed += ctx => OnFire(true);
        _inputActions.Player.Fire.canceled += ctx => OnFire(false);
    }

    void Start()
    {
        mainCamera = Camera.main;
    }

    void OnEnable()
    {
        _inputActions.Player.Enable();
    }

    private void Update()
    {
        if (isFiring && Time.time > timeOfLastShot + reload)
        {
            timeOfLastShot = Time.time;
            SpawnBullet();
        }

        // transform.Translate(direction * speed * Time.deltaTime);
    }
    private void FixedUpdate()
    {

        Vector3 curPos = transform.position;
        curPos.x = curPos.x + posChange.x * movementSpeed;
        curPos.y = curPos.y + posChange.y * movementSpeed;
        transform.position = curPos;
        
        
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        posChange = context.ReadValue<Vector2>();
    }



    private void OnFire(bool isFiring)
    {
        this.isFiring = isFiring;
    }


    private void SpawnBullet()
    {
        // Calculate spawn position
        Vector3 spawnPosition = transform.position + bulletSpawnOffset;

        // Instantiate bullet
        GameObject bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
        // bullet.layer = LayerMask.NameToLayer("Team1Projectile");
        // Add bullet behavior component
        st_BulletBehavior bulletBehavior = bullet.GetComponent<st_BulletBehavior>();
        // Initialize bullet with speed and direction
        bulletBehavior.Initialize(bulletSpeed, Vector3.up);
    }
    void OnDisable()
    {
        _inputActions.Player.Disable();
    }
}
