using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;

public class MenuTitle : MonoBehaviour
{
    [SerializeField] MMF_Player shakeFeedback;

    [SerializeField] float minShakeCooldown;
    [SerializeField] float maxShakeCooldown;
    public void Init()
    {
        StopAllCoroutines();
        StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        while(true)
        {
            yield return new WaitForSecondsRealtime(Random.Range(minShakeCooldown,maxShakeCooldown));
            shakeFeedback.PlayFeedbacks();
            //yield return StartCoroutine(shakeFeedback.PlayFeedbacksCoroutine(transform.position, 1f, false));

        }
    }
}
