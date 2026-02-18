using System;
using UnityEngine;

public class PlayerHealth : HealthComponent
{
    private PlayerStatsHandler playerStatsHandler;

    private void Start()
    {
        playerStatsHandler = GetComponent<PlayerStatsHandler>();
    }

    public override void ChangeMaxHealth(int maxHealthChange)
    {
        return;
    }

    public override void ChangeHealth(int heathChange, Vector3 sourcePosition = default)
    {
        if (health <= 0) return;

        OnHealthChange?.Invoke();

        if (knockback != null && sourcePosition != default) { knockback.ApplyKnockback(heathChange, sourcePosition); }

        if (heathChange <= 0 && smallDamageFeedback != null && bigDamageFeedback != null)
        {
            if (heathChange > -15)
            {
                smallDamageFeedback.PlayFeedbacks();
            }
            else bigDamageFeedback.PlayFeedbacks();
        }

        int newHealth = health + heathChange;
        health = Mathf.Clamp(newHealth, 0, maxHealth);

        Events.GameEvents.EntityHeathUpdate?.Invoke(gameObject, health, Convert.ToInt32(playerStatsHandler.FinalMaxHealth));

        CheckHealth();
    }
}
