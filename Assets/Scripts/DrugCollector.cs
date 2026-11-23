using UnityEngine;

public class DrugCollector : MonoBehaviour
{
    [SerializeField] private PlayerHealth _health;

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.TryGetComponent(out Drug drug))
        {
            _health.GetHealing(drug.HealingPower);
            Destroy(drug.gameObject);
        }
    }
}
