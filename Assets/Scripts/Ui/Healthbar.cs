using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{

    [SerializeField] Slider healthBar;
    [SerializeField] GameObject healthBarEntity;
    [SerializeField] TMP_Text healthbarCount;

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
            UpdateHealthbar(healthBarEntity, healthComponent.Health,healthComponent.MaxHealth);
        }
    }

    private void UpdateHealthbar(GameObject entity, int newHealth,int newMaxHealth)
    {
        if (entity != healthBarEntity) return;

        healthBar.maxValue = newMaxHealth;
        healthBar.value = newHealth;
        healthbarCount.text = $"{newHealth} / {newMaxHealth}";
    }
}
