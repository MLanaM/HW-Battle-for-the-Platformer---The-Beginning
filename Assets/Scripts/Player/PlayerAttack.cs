using UnityEngine;

public class PlayerAttack : BaseAttack
{
    public void TryToAttack(bool isAttackInput)
    {
        if (!isAttackInput)
            return;

        base.TryToAttack();
    }
}