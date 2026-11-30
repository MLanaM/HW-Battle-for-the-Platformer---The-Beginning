using UnityEngine;

[RequireComponent(typeof(EnemyMovement), typeof(BaseAttack), typeof(PursuitCheck))]
[RequireComponent(typeof(Health), typeof(DrugCollector), typeof(DisableBehavioursDeathHandler))]

public class Enemy : MonoBehaviour
{
    private DisableBehavioursDeathHandler _deathHandler;
    private Animator _animator;
    private EnemyMovement _movement;
    private BaseAttack _attack;
    private PursuitCheck _pursuitCheck;

    private void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        _deathHandler = GetComponent<DisableBehavioursDeathHandler>();
        _movement = GetComponent<EnemyMovement>();
        _attack = GetComponent<BaseAttack>();
        _pursuitCheck = GetComponent<PursuitCheck>();
    }

    private void OnEnable()
    {
        GetComponent<DrugCollector>().DrugCollected += GetComponent<Health>().TakeDamage;
        GetComponent<Health>().Hit += GetHit;
        GetComponent<Health>().Died += Die;
    }

    private void OnDisable()
    {
        GetComponent<DrugCollector>().DrugCollected -= GetComponent<Health>().TakeDamage;
        GetComponent<Health>().Hit -= GetHit;
        GetComponent<Health>().Died -= Die;
    }

    private void Update()
    {
        UpdateActionState();
    }

    private void FixedUpdate()
    {
        _movement.PerformMovement();
    }

    private void UpdateActionState()
    {
        if (!_pursuitCheck.TryFindTarget(out Collider2D collider))
        {
            _movement.Patrol();
            return;
        }

        float targetX = collider.transform.position.x;

        if (_pursuitCheck.CanAttack())
        {
            _movement.TurnToTarget(targetX);
            _attack.TryToAttack();
            return;
        }

        _movement.Pursue(targetX);
    }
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