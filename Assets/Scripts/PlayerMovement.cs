using UnityEngine;

public class PlayerMovement : BaseMovement
{
    [SerializeField] private InputService _inputService;
    [SerializeField] private Jump _jump;

    public void UpdateMovementState()
    {
        _direction = _inputService.GetDirection();

        FlipReview();

        _jump.TryToJump(_inputService.DetectJumpInput());
    }

    public void PerformMovement() =>
        Move();
}