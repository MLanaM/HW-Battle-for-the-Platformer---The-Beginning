using UnityEngine;

[RequireComponent(typeof(PlayerMovement), typeof(InputService), typeof(PlayerAttack))]
[RequireComponent(typeof(Health), typeof(DrugCollector), typeof(DisableBehavioursDeathHandler))]

public class Player : MonoBehaviour
{
    private DisableBehavioursDeathHandler _deathHandler;
    private Animator _animator;
    private InputService _inputService;
    private PlayerMovement _movement;
    private PlayerAttack _attack;

    private void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        _deathHandler = GetComponent<DisableBehavioursDeathHandler>();
        _movement = GetComponent<PlayerMovement>();
        _inputService = GetComponent<InputService>();
        _attack = GetComponent<PlayerAttack>();
    }

    private void OnEnable()
    {
        GetComponent<DrugCollector>().DrugCollected += GetComponent<Health>().GetHealing;
        GetComponent<Health>().Hit += GetHit;
        GetComponent<Health>().Died += Die;
    }

    private void OnDisable()
    {
        GetComponent<DrugCollector>().DrugCollected -= GetComponent<Health>().GetHealing;
        GetComponent<Health>().Hit -= GetHit;
        GetComponent<Health>().Died -= Die;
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

    private void GetHit()
    {
        _animator.SetTrigger(AnimatorData.Params.Hit);
    }

    private void Die()
    {
        _animator.SetTrigger(AnimatorData.Params.Dead);
        _deathHandler.DisableComponents();
    }
}
