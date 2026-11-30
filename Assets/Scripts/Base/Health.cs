using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int MaxHealth;

    private float bonusDivisor = 10f;

    public event Action Hit;
    public event Action Died;
    public event Action<int> OverHealed;

    public int CurrentHealth { get; protected set; }

    private void Awake()
    {
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        Hit?.Invoke();

        if (CurrentHealth > 0)
            return;

        CurrentHealth = 0;
        Died?.Invoke();
    }

    public void GetHealing(int HealingCount)
    {
        int newHealthAmount = CurrentHealth + HealingCount;

        if (newHealthAmount > MaxHealth)
        {
            int overHealBonus = Mathf.CeilToInt((newHealthAmount - MaxHealth) / bonusDivisor);
            OverHealed?.Invoke(overHealBonus);
            newHealthAmount = MaxHealth;
        }

        CurrentHealth = newHealthAmount;
    }
}