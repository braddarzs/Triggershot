using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;


public class AmbientSound : MonoBehaviour
{
    [SerializeField] MMF_Player loopedAmbientFeedback;
    [SerializeField] MMF_Player ambientFeedback;

    [SerializeField] bool loopSound;
    [SerializeField] float timeBetweenAmbient = 5f;

    private Coroutine ambientRoutine;

    private void OnEnable()
    {
        if (loopSound)
        {
            loopedAmbientFeedback?.PlayFeedbacks();
        }
        else
        {
            ambientRoutine = StartCoroutine(PlayAmbientRoutine());
        }
    }

    private void OnDisable()
    {
        if (ambientRoutine != null)
        {
            StopCoroutine(ambientRoutine);
        }

        loopedAmbientFeedback?.StopFeedbacks();
    }

    private IEnumerator PlayAmbientRoutine()
    {
        while (true)
        {
            ambientFeedback?.PlayFeedbacks();

            yield return new WaitForSeconds(timeBetweenAmbient);
        }
    }
}