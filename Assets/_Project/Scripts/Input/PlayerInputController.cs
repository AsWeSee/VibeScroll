using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    [SerializeField] private MovementSystem _movementSystem;
    [SerializeField] private WeaponSystem _weaponSystem;
    [SerializeField] private PlayerInput playerInput;


    public void OnMove(InputAction.CallbackContext context)
    {
        _movementSystem.Move(context.ReadValue<Vector2>());
        Debug.Log("Move: " + context.ReadValue<Vector2>());
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        _weaponSystem.Fire();
    }
}