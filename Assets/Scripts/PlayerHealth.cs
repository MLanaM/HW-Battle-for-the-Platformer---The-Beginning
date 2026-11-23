using UnityEngine;

public class PlayerHealth : BaseHealth
{
    [SerializeField] private Wallet _wallet;

    private float bonusDivisor = 10f;

    public void GetHealing(int HealingCount)
    {
        int newHealthAmount = CurrentHealth + HealingCount;

        if (newHealthAmount > MaxHealth)
        {
            int overHealthBonus = Mathf.CeilToInt((newHealthAmount - MaxHealth) / bonusDivisor);
            _wallet.AddCoins(overHealthBonus);
            newHealthAmount = MaxHealth;
        }

        CurrentHealth = newHealthAmount;
    }
}
