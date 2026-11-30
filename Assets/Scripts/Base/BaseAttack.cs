using UnityEngine;

public class BaseAttack : MonoBehaviour
{
    [SerializeField] private Transform _damagePoint;
    [SerializeField] private LayerMask _damageLayer;
    [SerializeField] private int _damagePower;

    private Animator _animator;
    private Vector2 _radius = new Vector2(1.5f, 3f);
    private float _angle = 0f;
    private float _attackCooldown = 0.5f;
    private float _nextAttackTime;

    private void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
    }

    public virtual void TryToAttack()
    {
        if (Time.time < _nextAttackTime)
            return;

        _nextAttackTime = Time.time + _attackCooldown;
        _animator.SetTrigger(AnimatorData.Params.Attack01);
        DealDamage();
    }

    private void DealDamage()
    {
        Collider2D collider = Physics2D.OverlapBox(_damagePoint.position, _radius, _angle, _damageLayer);

        if (collider != null && collider.TryGetComponent<Health>(out var health))
            health.TakeDamage(_damagePower);
    }
}