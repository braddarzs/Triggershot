using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    [SerializeField] HealthComponent healthComponent;

    private void OnEnable()
    {
        healthComponent.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        healthComponent.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        Destroy(gameObject);
        Events.EnemyEvents.EnemyDeath?.Invoke();
    }
}
