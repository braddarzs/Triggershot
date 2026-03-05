using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;

public class Briefcase : MonoBehaviour
{
    private bool collected;
    [SerializeField] MMF_Player BriefcaseIdleFeedback;
    [SerializeField] MMF_Player BriefcaseOpenFeedback;
    private Coroutine idleRoutine;

    private void Start()
    {
        BriefcaseIdleFeedback.PlayFeedbacks();
       // idleRoutine = StartCoroutine(IdleRoutine());
    }

    private IEnumerator IdleRoutine()
    {
        while (true)
        {
            yield return BriefcaseIdleFeedback.PlayFeedbacksCoroutine(this.transform.position, 1.0f, false);
        }
    }

    private IEnumerator CollectRoutine()
    {
        yield return BriefcaseOpenFeedback.PlayFeedbacksCoroutine(this.transform.position, 1.0f, false);
        Events.UpgradeEvents.TriggerUpgrade?.Invoke("Random");
        Destroy(gameObject);
    }


    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.CompareTag("Player") && !collected)
        {
           // StopCoroutine(idleRoutine);
           BriefcaseIdleFeedback.StopFeedbacks();
            collected = true;

            StartCoroutine(CollectRoutine());
        }
    }
}
