using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    [SerializeField] protected int MaxHealth;

    private Animator _animator;

    public int CurrentHealth { get; protected set; }

    private void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        _animator.SetTrigger(AnimatorData.Params.Hit);

        if (CurrentHealth > 0)
            return;

        CurrentHealth = 0;
        _animator.SetTrigger(AnimatorData.Params.Dead);
        DisableComponents();
    }

    private void DisableComponents()
    {
        foreach (MonoBehaviour behaviour in GetComponents<MonoBehaviour>())
            if (behaviour != this)
                behaviour.enabled = false;

        if (TryGetComponent<Collider2D>(out Collider2D collider))
            collider.enabled = false;

        if (TryGetComponent<Rigidbody2D>(out Rigidbody2D rigidbody))
            rigidbody.simulated = false;
    }
}