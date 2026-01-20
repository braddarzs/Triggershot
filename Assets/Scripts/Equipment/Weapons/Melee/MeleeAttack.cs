using System;
using System.Collections;
using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    [SerializeField] GameObject attackArea;
    [SerializeField] int damage;
    [SerializeField] string tagToAttack;
    [SerializeField] float attackCooldown;
    [SerializeField] AudioClip hurtSound;
    [HideInInspector]
    public Vector3 center;
    [HideInInspector]
    public float radius;

    public bool onCooldown = false;
    public AttackRange attackRange;

    public virtual void Start()
    {
        radius = attackArea.transform.lossyScale.x * 0.5f;   
        attackRange = attackArea.GetComponent<AttackRange>();
    }

    public virtual void Attack()
    {
        center = attackArea.transform.position;
        Collider[] hits = Physics.OverlapSphere(center, radius);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag(tagToAttack))
            {
                HealthComponent healthComponent = hit.transform.GetComponent<HealthComponent>();
                if (healthComponent != null)
                {
                    StartCoroutine(AttackCooldown());
                    healthComponent.ChangeHealth(-10,center);
                    Events.SoundEvents.PlaySound?.Invoke(hurtSound, healthComponent.gameObject,healthComponent.gameObject.transform.position, false, .5f, .8f, .8f);
                }
                break;
            }
        }
    }

    public virtual IEnumerator AttackCooldown()
    {
        onCooldown = true;
        yield return new WaitForSeconds(attackCooldown);
        onCooldown = false;
    }
}
