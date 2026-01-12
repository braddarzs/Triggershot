using MoreMountains.Feedbacks;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class HealthComponent : MonoBehaviour
{
    [SerializeField] int maxHealth = 100;
    [SerializeField] int health = 100;
    public virtual int Health => health;
    public virtual int MaxHealth => maxHealth;

    public event Action OnDeath;

    public UnityEvent OnHealthChange;

    public MMF_Player smallDamageFeedback;
    public MMF_Player bigDamageFeedback;

    [SerializeField] bool destroyOnDeath;

    [SerializeField] Knockback knockback;

    private void Start()
    {
        Events.GameEvents.EntityHeathUpdate?.Invoke(gameObject, health, maxHealth);
    }

    public virtual void ChangeMaxHealth(int maxHealthChange)
    {
        maxHealth = Mathf.Clamp(maxHealth + maxHealthChange, 0, 1000000);
    }

    public virtual void ChangeHealth(int heathChange, Vector3 sourcePosition = default)
    {
        if (health <= 0) return;

        OnHealthChange?.Invoke();

        if (knockback != null && sourcePosition != default) { knockback.ApplyKnockback(heathChange, sourcePosition); }

        if(heathChange <= 0 && smallDamageFeedback != null && bigDamageFeedback != null)
        {
            if(heathChange > -15)
            {
                smallDamageFeedback.PlayFeedbacks();
            }
            else bigDamageFeedback.PlayFeedbacks();
        }

        int newHealth = health + heathChange;
        health = Mathf.Clamp(newHealth, 0, maxHealth);

        Events.GameEvents.EntityHeathUpdate?.Invoke(gameObject, health,maxHealth);

        CheckHealth();
    }

    public virtual void CheckHealth()
    {
        if (health <= 0) OnDeath?.Invoke();
    }
}
