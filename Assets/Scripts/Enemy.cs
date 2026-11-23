using UnityEngine;

[RequireComponent(typeof(EnemyMovement), typeof(BaseAttack), typeof(PursuitCheck))]

public class Enemy : MonoBehaviour
{
    private EnemyMovement _movement;
    private BaseAttack _attack;
    private PursuitCheck _pursuitCheck;

    private void Awake()
    {
        _movement = GetComponent<EnemyMovement>();
        _attack = GetComponent<BaseAttack>();
        _pursuitCheck = GetComponent<PursuitCheck>();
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
        if (!_pursuitCheck.IsPursued(out Collider2D collider))
        {
            _movement.Patrol();
            return;
        }

        float targetX = collider.transform.position.x;

        if (_pursuitCheck.IsAttacked())
        {
            _movement.TurnToTarget(targetX);
            _attack.TryToAttack();
            return;
        }

        _movement.Pursue(targetX);
    }
}