using UnityEngine;

public class BaseAttack : MonoBehaviour
{
    [SerializeField] private Transform _damagePoint;
    [SerializeField] private LayerMask _damageLayer;
    [SerializeField] private int _damagePower;

    private Animator _animator;

    private Vector2 _radius = new Vector2(1.5f, 3f);
    private float _angle = 0f;
    private bool _wasAttacked;

    private void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
    }

    private void LateUpdate()
    {
        if (!IsAttacked() || !_wasAttacked)
            return;

        _wasAttacked = false;
        DealDamage();
    }

    public virtual void TryToAttack()
    {
        if (IsAttacked())
            return;

        _wasAttacked = true;
        _animator.SetTrigger(AnimatorData.Params.Attack01);
    }

    private bool IsAttacked()
    {
        int attackHash = AnimatorData.Params.Attack01;

        bool isAlreadyAttack = _animator.GetCurrentAnimatorStateInfo(0).shortNameHash == attackHash;
        bool isEnteringAttack = _animator.IsInTransition(0) && _animator.GetNextAnimatorStateInfo(0).shortNameHash == attackHash;

        return isAlreadyAttack || isEnteringAttack;
    }

    private void DealDamage()
    {
        Collider2D collider = Physics2D.OverlapBox(_damagePoint.position, _radius, _angle, _damageLayer);

        if (collider != null && collider.TryGetComponent<BaseHealth>(out var health))
            health.TakeDamage(_damagePower);
    }
}