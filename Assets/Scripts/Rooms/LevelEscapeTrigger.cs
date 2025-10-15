using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEscapeTrigger : MonoBehaviour
{
    [SerializeField] int timeToEscape;
    private bool hasTriggered = false;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        hasTriggered = true;
        Events.GameEvents.ExitEnabled?.Invoke(timeToEscape);
        StartCoroutine(EscapeCountdown(timeToEscape));
    }

    private IEnumerator EscapeCountdown(int time)
    {
        yield return new WaitForSeconds(time);

        Debug.Log("you lose");
        SceneManager.LoadScene("Test");
    }
}
