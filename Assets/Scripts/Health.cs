using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthComponent : MonoBehaviour
{
    [SerializeField] int maxHealth = 100;
    [SerializeField] int health = 100;
    public virtual int Health => health;
    public virtual int MaxHealth => maxHealth;

    public event Action OnDeath;

    [SerializeField] bool destroyOnDeath;

    private void Start()
    {
        Events.GameEvents.EntityHeathUpdate?.Invoke(gameObject, health, maxHealth);
    }

    public virtual void ChangeMaxHealth(int maxHealthChange)
    {
        maxHealth = Mathf.Clamp(maxHealth + maxHealthChange, 0, 1000000);
    }

    public virtual void ChangeHealth(int heathChange)
    {
        if (health <= 0) return;

        int newHealth = health + heathChange;
        //Debug.Log($"Old health of {gameObject.name} was {health} and new health is {newHealth}");
        health = Mathf.Clamp(newHealth, 0, maxHealth);

        Events.GameEvents.EntityHeathUpdate?.Invoke(gameObject, health,maxHealth);

        CheckHealth();
    }

    public virtual void CheckHealth()
    {
        if (health <= 0) OnDeath?.Invoke();
    }
}
