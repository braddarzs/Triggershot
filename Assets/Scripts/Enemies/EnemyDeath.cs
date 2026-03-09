using DG.Tweening;
using MoreMountains.Feedbacks;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;

public class EnemyDeath : MonoBehaviour
{
    [SerializeField] BehaviorGraphAgent behaviourAgent;
    [SerializeField] MMF_Player deathFeedback;
    [SerializeField] bool canSpawnGlitch;


    public void HandleDeath()
    {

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

        Destroy(gameObject,10f);
    }
}
