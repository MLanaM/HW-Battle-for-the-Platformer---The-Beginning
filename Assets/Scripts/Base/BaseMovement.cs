using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public abstract class BaseMovement : MonoBehaviour
{
    [SerializeField] protected float _moveSpeed = 5f;

    private Rigidbody2D _rigidbody;
    private Animator _animator;

    protected float _direction;

    protected virtual void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    protected virtual void Move()
    {
        _rigidbody.linearVelocity = new Vector2(_direction * _moveSpeed, _rigidbody.linearVelocity.y);
        AnimatorUpdate();
    }

    protected virtual void FlipReview()
    {
        if (_direction != 0)
            Flip(_direction < 0);
    }

    protected void Flip(bool lookLeft)
    {
        Vector3 rotation = transform.rotation.eulerAngles;

        rotation.y = lookLeft ? 180f : 0f;

        transform.rotation = Quaternion.Euler(rotation);
    }

    private void AnimatorUpdate() =>
        _animator?.SetFloat(AnimatorData.Params.Horizontal, Mathf.Abs(_direction));
}
