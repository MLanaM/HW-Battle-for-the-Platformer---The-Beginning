using UnityEngine;

public class EnemyMovement : BaseMovement
{
    private float _patrolDistance = 5f;
    private float _patrolStartX;
    private float _patrolDirection = 1f;
    private float _horizontalDeviation = 0.15f;

    private bool _isPatrolling;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_isPatrolling || !collision.gameObject.TryGetComponent<Wall>(out Wall wall))
            return;

        ReversePatrol();
        _direction = _patrolDirection;
        FlipReview();
    }

    public void Patrol()
    {
        if (!_isPatrolling)
        {
            _isPatrolling = true;
            _patrolStartX = transform.position.x;
        }

        float distance = Mathf.Abs(transform.position.x - _patrolStartX);

        if (distance >= _patrolDistance)
            ReversePatrol();

        _direction = _patrolDirection;
        FlipReview();
    }

    public void TurnToTarget(float targetX)
    {
        _isPatrolling = false;
        _direction = 0f;

        float targetDirection = GetDirection(targetX);

        if (targetDirection != 0f)
            Flip(targetDirection < 0f);
    }

    public void Pursue(float targetX)
    {
        _isPatrolling = false;
        _direction = GetDirection(targetX);
        FlipReview();
    }

    public void PerformMovement() =>
        Move();

    private float GetDirection(float targetX)
    {
        float directionX = targetX - transform.position.x;

        if (Mathf.Abs(directionX) <= _horizontalDeviation)
            return 0f;

        return Mathf.Sign(directionX);
    }

    private void ReversePatrol()
    {
        _patrolDirection *= -1f;
        _patrolStartX = transform.position.x;
    }
}