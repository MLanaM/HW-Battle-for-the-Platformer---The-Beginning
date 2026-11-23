using UnityEngine;

[RequireComponent(typeof(PlayerMovement), typeof(InputService), typeof(PlayerAttack))]

public class Player : MonoBehaviour
{
    private PlayerMovement _movement;
    private InputService _inputService;
    private PlayerAttack _attack;

    private void Awake()
    {
        _movement = GetComponent<PlayerMovement>();
        _inputService = GetComponent<InputService>();
        _attack = GetComponent<PlayerAttack>();
    }

    private void Update()
    {
        _movement.UpdateMovementState();

        UpdateAttackState();
    }

    private void FixedUpdate()
    {
        _movement.PerformMovement();
    }

    private void UpdateAttackState() =>
        _attack.TryToAttack(_inputService.DetectAttackInput());
}
