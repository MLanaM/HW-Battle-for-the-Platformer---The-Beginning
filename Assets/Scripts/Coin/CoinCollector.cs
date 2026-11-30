using System;
using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    public event Action<int> CoinCollected;

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.TryGetComponent(out Coin coin))
        {
            CoinCollected?.Invoke(coin.Nominal);
            coin.Collect();
        }
    }
}
