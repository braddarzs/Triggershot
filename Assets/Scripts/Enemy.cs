
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class Enemy : MonoBehaviour
{
    Transform target;
    NavMeshAgent agent;
    [SerializeField] Animator animator;
    [SerializeField] AudioClip groanClip;
    [SerializeField] AudioClip spawnClip;

    private void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        Events.SoundEvents.PlaySound?.Invoke(spawnClip, gameObject,gameObject.transform.position, true,1f, 1f, 1.2f);
        StartCoroutine(RandomGroans());
    }

    void Update()
    {
        //if (target != null)
        //{
           // NavMeshHit hit;
           // if (NavMesh.SamplePosition(target.position, out hit, 1.0f, NavMesh.AllAreas))
          // {
           //     agent.SetDestination(hit.position);
            //}
        //}

        float speed = agent.velocity.magnitude;
        animator.SetFloat("Speed", speed);
    }

    private IEnumerator RandomGroans()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(5, 20));
            Events.SoundEvents.PlaySound?.Invoke(groanClip, gameObject,gameObject.transform.position, true, 1f, 1f, 1.2f);
        }
    }

}
