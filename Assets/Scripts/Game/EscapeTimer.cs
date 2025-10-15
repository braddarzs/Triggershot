using System.Collections;
using TMPro;
using UnityEngine;

public class EscapeTimer : MonoBehaviour
{
    [SerializeField] TMP_Text escapeTimer;
    [SerializeField] TMP_Text escapeTitle;

    private void OnEnable()
    {
        Events.GameEvents.ExitEnabled += StartEscape;
    }
    private void OnDisable()
    {
        Events.GameEvents.ExitEnabled -= StartEscape;
    }

    private void StartEscape(int timeToEscape)
    {
        escapeTimer.gameObject.SetActive(true);
        escapeTitle.gameObject.SetActive(true);
        StartCoroutine(EscapeCountdown(timeToEscape));
    }

    private IEnumerator EscapeCountdown(int timeRemaining)
    {
        while (timeRemaining > 0)
        {
            escapeTimer.text = timeRemaining.ToString();
            yield return new WaitForSeconds(1f);
            timeRemaining--;
        }

        escapeTimer.text = "0";
    }

}
