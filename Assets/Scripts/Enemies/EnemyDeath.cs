using DG.Tweening;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;

public class EnemyDeath : MonoBehaviour
{
    [SerializeField] HealthComponent healthComponent;
    [SerializeField] Animator animator;
    [SerializeField] GameObject intelPrefab;
    [SerializeField] float intelChance;
    [SerializeField] int intelReward;
    [SerializeField] AudioClip deathClip;
    [SerializeField] BehaviorGraphAgent behaviourAgent;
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
        float roll = Random.Range(0f, 1f);
        if(roll  <= intelChance)
        {
            GameObject intel = Instantiate(intelPrefab);
            intel.GetComponent<Intel>().intelAmount = intelReward;
            intel.transform.position = gameObject.transform.position;
        }
        Events.SoundEvents.PlaySound?.Invoke(deathClip, gameObject,gameObject.transform.position, false, 1f, 1f, 1.2f);
        gameObject.tag = "Untagged";
        Events.EnemyEvents.EnemyDeath?.Invoke();

        if (behaviourAgent != null)
        {
            behaviourAgent.SetVariableValue("Dead", true);
        }

        gameObject.GetComponent<CapsuleCollider>().enabled = false;

        if(gameObject.GetComponent<NavMeshAgent>() != null) gameObject.GetComponent<NavMeshAgent>().enabled = false;

        animator.SetTrigger("Death");

        transform.DOMoveY(transform.position.y - .25f, 1f);
        Destroy(gameObject,2f);
    }
}
