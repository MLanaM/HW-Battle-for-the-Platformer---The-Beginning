using System;
using UnityEngine;

public class DrugCollector : MonoBehaviour
{
    public event Action<int> DrugCollected;

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.TryGetComponent(out Drug drug))
        {
            DrugCollected?.Invoke(drug.Power);
            drug.Collect();
        }
    }
}
