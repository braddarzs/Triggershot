using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Pull : MonoBehaviour
{
    float strength;
    float range;
    float duration;
    bool triggered;

    [SerializeField] GameObject pullVisual;
    [SerializeField] MMF_Player explosionFeedback;
    [SerializeField] LayerMask enemyLayer;
    public void Init(float strength, float range,float duration)
    {
        this.strength = strength;
        this.range = range;
        this.duration = duration;

    }

    private void OnCollisionEnter(Collision collision)
    {
        if(!triggered)
        {
            Trigger();
            triggered = true;
            GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        }
    }

    public void Trigger()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, range, enemyLayer);

        foreach (Collider hit in hits)
        {
            NavMeshAgent agent = hit.GetComponent<NavMeshAgent>();
            if (agent != null && agent.enabled)
            {
                StartCoroutine(PullAgent(agent));
            }
        }

        pullVisual.SetActive(false);
        StartCoroutine(DestroyAfterFeedback());
    }

    IEnumerator PullAgent(NavMeshAgent agent)
    {
        float timer = 0f;

        // Stop AI movement
        agent.isStopped = true;

        while (timer < duration)
        {
            if (!agent) yield break;

            Vector3 dir = (transform.position - agent.transform.position);
            dir.y = 0f;
            float distance = dir.magnitude;

            if (distance < 0.3f)
                break;

            // Falloff so it feels natural
            float pullStrength = strength * (1f - (distance / range));

            Vector3 move = dir.normalized * pullStrength * Time.deltaTime;

            agent.Move(move);

            timer += Time.deltaTime;
            yield return null;
        }

        agent.isStopped = false;
    }

    private IEnumerator DestroyAfterFeedback()
    {
        yield return explosionFeedback.PlayFeedbacksCoroutine(transform.position,1f,false);

        Destroy(gameObject);
    }

}