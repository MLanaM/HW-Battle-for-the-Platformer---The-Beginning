using UnityEngine;

public class DisableBehavioursDeathHandler : MonoBehaviour
{
    public void DisableComponents()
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
