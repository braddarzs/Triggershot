using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    private bool canExit = false;

    private void OnEnable()
    {
        Events.GameEvents.ExitEnabled += () => canExit = true;
    }

    private void OnDisable()
    {
        Events.GameEvents.ExitEnabled -= () => canExit = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player") || !canExit) return;

        SceneManager.LoadScene("Test");
    }
}
