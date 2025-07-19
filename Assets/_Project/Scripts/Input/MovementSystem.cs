using UnityEngine;

public class MovementSystem : MonoBehaviour
{
    public float speed = 10f;

    [SerializeField] private float moveSpeed = 5f;

    private Camera mainCamera;
    private float objectWidth;
    private float objectHeight;
    public Rigidbody rb;



    void Start()
    {
        mainCamera = Camera.main;

        // get object width and height from boxCollider
        objectWidth = GetComponent<BoxCollider>().bounds.extents.x;
        objectHeight = GetComponent<BoxCollider>().bounds.extents.y;
    }

    void Update()
    {

        // Получаем границы экрана в мировых координатах
        Vector3 screenCenter = mainCamera.transform.position;
        screenCenter.z = 0f;

        Vector3 leftBoundary = screenCenter - new Vector3(mainCamera.orthographicSize * mainCamera.aspect, 0f, 0f);
        Vector3 rightBoundary = screenCenter + new Vector3(mainCamera.orthographicSize * mainCamera.aspect, 0f, 0f);
        Vector3 topBoundary = screenCenter + new Vector3(0f, mainCamera.orthographicSize, 0f);
        Vector3 bottomBoundary = screenCenter - new Vector3(0f, mainCamera.orthographicSize, 0f);

        // Ограничиваем движение границами экрана с учетом индивидуальных отступов
        Vector3 newPosition = transform.position;
        newPosition.x = Mathf.Clamp(newPosition.x, leftBoundary.x + objectWidth, rightBoundary.x - objectWidth);
        newPosition.y = Mathf.Clamp(newPosition.y, bottomBoundary.y + objectHeight, topBoundary.y - objectHeight);

        transform.position = newPosition;

    }

    public void Move(Vector3 direction)
    {
        rb.linearVelocity = direction * speed;
    }

}