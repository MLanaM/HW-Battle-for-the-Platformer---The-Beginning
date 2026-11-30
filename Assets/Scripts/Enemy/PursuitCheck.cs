using UnityEngine;

public class PursuitCheck : MonoBehaviour
{
    [SerializeField] private Transform _pursuitCheck;
    [SerializeField] private LayerMask _pursuitLayer;

    private Vector2 _pursuitRadius = new Vector2(15f, 7f);
    private Vector2 _attackRadius = new Vector2(2.5f, 1f);
    private float _angle = 0f;

    public bool TryFindTarget(out Collider2D collider) =>
        collider = Physics2D.OverlapBox(_pursuitCheck.position, _pursuitRadius, _angle, _pursuitLayer);

    public bool CanAttack() =>
        Physics2D.OverlapBox(_pursuitCheck.position, _attackRadius, _angle, _pursuitLayer);
}
