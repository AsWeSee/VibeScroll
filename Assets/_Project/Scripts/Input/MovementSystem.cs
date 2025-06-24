using UnityEngine;

public class MovementSystem : MonoBehaviour
{
    public float speed = 10f;

    [SerializeField] private float moveSpeed = 5f;

    [Header("Boundary Offsets")]
    [SerializeField] private float topBoundaryOffset = 0f;
    [SerializeField] private float bottomBoundaryOffset = 0f;
    [SerializeField] private float leftBoundaryOffset = 0f;
    [SerializeField] private float rightBoundaryOffset = 0f;


    private Camera mainCamera;
    private Vector2 screenBounds;
    private float objectWidth;
    private float objectHeight;
    public Rigidbody rb;



    void Start()
    {
        mainCamera = Camera.main;
        // Получаем границы экрана в мировых координатах
        screenBounds = mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, -mainCamera.transform.position.z));
        Debug.Log("Screen Bounds: " + screenBounds);

        // get object width and height from boxCollider
        objectWidth = GetComponent<BoxCollider>().bounds.extents.x;
        objectHeight = GetComponent<BoxCollider>().bounds.extents.y;
    }

    void Update()
    {

        // Ограничиваем движение границами экрана с учетом индивидуальных отступов
        Vector3 newPosition = transform.position;
        newPosition.x = Mathf.Clamp(newPosition.x,
            -screenBounds.x + objectWidth + leftBoundaryOffset,
            screenBounds.x - objectWidth - rightBoundaryOffset);
        newPosition.z = Mathf.Clamp(newPosition.z,
            -screenBounds.y + objectHeight + bottomBoundaryOffset,
            screenBounds.y - objectHeight - topBoundaryOffset);

        transform.position = newPosition;

    }

    public void Move(Vector3 direction)
    {
        rb.linearVelocity = direction * speed;
    }

}