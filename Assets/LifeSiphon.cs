using UnityEngine;

public class LifeSiphon : MonoBehaviour
{

    HealthComponent playerHealth;

    [SerializeField] int siphonHeal;

    private void Start()
    {
        playerHealth = GetComponent<HealthComponent>();
    }
    private void OnEnable()
    {
        Events.EnemyEvents.EnemyDeath += OnEnemyKilled;
    }

    private void OnDisable()
    {
        Events.EnemyEvents.EnemyDeath -= OnEnemyKilled;
    }

    private void OnEnemyKilled(Vector3 _)
    {
        playerHealth.ChangeHealth(siphonHeal);
    }
}
