using UnityEngine;

public class InputService : MonoBehaviour
{
    public float GetDirection() =>
        Input.GetAxis(InputConstans.Horizontal);

    public bool DetectJumpInput() =>
        Input.GetButtonDown(InputConstans.Jump);

    public bool DetectAttackInput() =>
        Input.GetButtonDown(InputConstans.Attack01);
}
