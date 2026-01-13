using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;

public class EndSafe : MonoBehaviour
{
    public bool canTrigger = false;
    [SerializeField] GameObject gameOverPrefab;
    [SerializeField] GameObject briefcase;
    [SerializeField] MMF_Player safeFeedback;
    [SerializeField] MMF_Player countdownFeedback;
    [SerializeField] MMF_Player finalCountdownFeedback;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            if(canTrigger)
            {
                StartEscape();
                canTrigger = false;
            }
        }
    }

    private void StartEscape()
    {
        briefcase.SetActive(false);
        safeFeedback.PlayFeedbacks();
        Events.GameEvents.ExitEnabled?.Invoke(60);
        StartCoroutine(EscapeCountdown(60));
    }

    private IEnumerator EscapeCountdown(int time)
    {
        for(int i = 0; i< 59; i++)
        {
            yield return new WaitForSeconds(1);
            countdownFeedback.PlayFeedbacks();
        }
        yield return new WaitForSeconds(1);
        finalCountdownFeedback.PlayFeedbacks();

        Instantiate(gameOverPrefab, GameObject.FindGameObjectWithTag("UI").transform);
    }
}

    


