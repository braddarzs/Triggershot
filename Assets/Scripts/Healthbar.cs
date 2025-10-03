using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{

    [SerializeField] Slider healthBar;
    [SerializeField] GameObject healthBarEntity;

    private void OnEnable()
    {
        Events.GameEvents.EntityHeathUpdate += UpdateHealthbar;
    }

    private void OnDisable()
    {
        Events.GameEvents.EntityHeathUpdate -= UpdateHealthbar;
    }

    private void Start()
    {
        if (!healthBarEntity) return;
        HealthComponent healthComponent = healthBarEntity.GetComponent<HealthComponent>();
        if (healthComponent != null)
        {
            UpdateHealthbar(healthBarEntity, healthComponent.Health);
        }
    }

    private void UpdateHealthbar(GameObject entity, int newHealth)
    {
        if (entity != healthBarEntity) return;

        healthBar.value = newHealth;
    }
}
