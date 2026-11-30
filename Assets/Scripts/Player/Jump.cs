using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public class Jump : MonoBehaviour
{
    private GroundCheck _groundCheck;
    private Rigidbody2D _rigidbody;
    private Animator _animator;
    private float _jumpForce = 8f;
    private bool _isAlreadyJump = false;

    private void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _groundCheck = GetComponent<GroundCheck>();
    }

    public void TryToJump(bool isJumpInput)
    {
        bool isGrounded = _groundCheck.IsGrounded();

        if (!isGrounded)
            return;

        if (_isAlreadyJump && _rigidbody.linearVelocityY <= 0.1f)
        {
            _isAlreadyJump = false;
            ChangeAnimation();
        }

        if (isJumpInput && !_isAlreadyJump)
        {
            _isAlreadyJump = true;
            _rigidbody.linearVelocityY = _jumpForce;
            ChangeAnimation();
        }
    }

    private void ChangeAnimation() =>
        _animator.SetBool(AnimatorData.Params.Jump, _isAlreadyJump);
}