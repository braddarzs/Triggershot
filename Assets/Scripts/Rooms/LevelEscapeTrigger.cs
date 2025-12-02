using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEscapeTrigger : MonoBehaviour
{
    [SerializeField] int timeToEscape;
    [SerializeField] GameObject gameOverPrefab;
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
        print("waiting" + time.ToString());
        yield return new WaitForSeconds(time);

        GameObject upgradesPanel = Instantiate(gameOverPrefab, GameObject.FindGameObjectWithTag("UI").transform);
    }
}
