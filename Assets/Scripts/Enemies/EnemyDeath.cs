using DG.Tweening;
using MoreMountains.Feedbacks;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;

public class EnemyDeath : MonoBehaviour
{
    [SerializeField] HealthComponent healthComponent;
    [SerializeField] GameObject intelPrefab;
    [SerializeField] float intelChance;
    [SerializeField] int intelReward;
    [SerializeField] BehaviorGraphAgent behaviourAgent;
    [SerializeField] MMF_Player deathFeedback;
    [SerializeField] bool canSpawnGlitch;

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

        deathFeedback.PlayFeedbacks();

        gameObject.tag = "Untagged";

        if (canSpawnGlitch) Events.EnemyEvents.EnemyDeath?.Invoke(transform.position);
        else Events.EnemyEvents.EnemyDeath?.Invoke(Vector3.zero);


        if (behaviourAgent != null)
        {
            behaviourAgent.SetVariableValue("Dead", true);
        }

        gameObject.GetComponent<CapsuleCollider>().enabled = false;

        if(gameObject.GetComponent<NavMeshAgent>() != null) gameObject.GetComponent<NavMeshAgent>().enabled = false;

        Destroy(gameObject,2f);
    }
}
