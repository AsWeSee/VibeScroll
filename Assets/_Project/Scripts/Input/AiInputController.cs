using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "AiInputController", menuName = "Game Data/AiInputController")]
public class AiInputController : ScriptableObject
{
    [SerializeField] private MovementSystem _movementSystem;
    [SerializeField] private WeaponSystem _weaponSystem;
    // private AIStrategyData _strategy;
    // public void Initialize(AIStrategyData strategy) { _strategy = strategy; }

    private void Start()
    {
        _weaponSystem.SetFiringState(true);
    }

    private void Update()
    {
        _movementSystem.Move(new Vector2(0, 0));
    }

}