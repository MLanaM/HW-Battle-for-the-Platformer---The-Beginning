using UnityEngine;

public class PlayerMovement : BaseMovement
{
    private InputService _inputService;
    private Jump _jump;

    protected override void Awake()
    {
        base.Awake();

        _inputService = GetComponent<InputService>();
        _jump = GetComponent<Jump>();
    }

    public void UpdateMovementState()
    {
        _direction = _inputService.GetDirection();

        FlipReview();

        _jump.TryToJump(_inputService.DetectJumpInput());
    }

    public void PerformMovement() =>
        Move();
}