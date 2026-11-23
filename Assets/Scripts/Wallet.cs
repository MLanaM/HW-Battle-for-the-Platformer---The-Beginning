using UnityEngine;

public class Wallet : MonoBehaviour
{
    public int CoinCount { get; private set; }

    public void AddCoins(int count)
    {
        int newCount = CoinCount + count;

        if (newCount >= 0)
            CoinCount = newCount;
    }
}
