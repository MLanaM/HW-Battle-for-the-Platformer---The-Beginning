using UnityEngine;

public static class AnimatorData
{
    public static class Params
    {
        public static readonly int Horizontal = Animator.StringToHash(nameof(Horizontal));
        public static readonly int Jump = Animator.StringToHash(nameof(Jump));
        public static readonly int Attack01 = Animator.StringToHash(nameof(Attack01));
        public static readonly int SuperAttack = Animator.StringToHash(nameof(SuperAttack));
        public static readonly int Hit = Animator.StringToHash(nameof(Hit));
        public static readonly int Dead = Animator.StringToHash(nameof(Dead));
    }
}
