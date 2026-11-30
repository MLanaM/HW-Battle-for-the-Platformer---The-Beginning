using UnityEngine;

[RequireComponent(typeof(Health), typeof(CoinCollector))]

public class Wallet : MonoBehaviour
{
    public int CoinCount { get; private set; }

    private void OnEnable()
    {
        GetComponent<Health>().OverHealed += AddCoins;
        GetComponent<CoinCollector>().CoinCollected += AddCoins;
    }

    private void OnDisable()
    {
        GetComponent<Health>().OverHealed -= AddCoins;
        GetComponent<CoinCollector>().CoinCollected -= AddCoins;
    }

    public void AddCoins(int count)
    {
        int newCount = CoinCount + count;

        if (newCount >= 0)
            CoinCount = newCount;
    }
}
