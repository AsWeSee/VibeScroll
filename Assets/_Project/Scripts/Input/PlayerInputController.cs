using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField] private MovementSystem _movementSystem;
    [SerializeField] private WeaponSystem _weaponSystem;
    [SerializeField] private PlayerInput playerInput;
    private InputSystem_Actions _inputActions;


    void Awake()
    {
        _weaponSystem = GetComponent<WeaponSystem>();
        _inputActions = new InputSystem_Actions();

        // Подписываемся на события действия "Fire"
        _inputActions.Player.Fire.performed += ctx => OnFire(true);
        _inputActions.Player.Fire.canceled += ctx => OnFire(false);
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        // Debug.Log("Move: " + context.ReadValue<Vector2>());
        _movementSystem.Move(context.ReadValue<Vector2>());
    }

    void OnEnable()
    {
        _inputActions.Player.Enable();
    }

    void OnDisable()
    {
        _inputActions.Player.Disable();
    }
    
    private void OnFire(bool isFiring)
    {
        // Просто передаем состояние "вкл/выкл" в систему оружия
        if (_weaponSystem != null)
        {
            _weaponSystem.SetFiringState(isFiring);
        }
    }
}