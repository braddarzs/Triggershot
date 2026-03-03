using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreen : MonoBehaviour
{
    [SerializeField] StatsTracker statsTracker;

    [SerializeField] GameObject endScreen;
    [SerializeField] TMP_Text timeTakenCount;
    [SerializeField] TMP_Text collectablesCount;

    [SerializeField] EndScreenCollectable[] endScreenCollectables;

    private void OnEnable()
    {
        Events.GameEvents.PlayerExit += SetupEndScreen;
    }

    private void OnDisable()
    {
        Events.GameEvents.PlayerExit -= SetupEndScreen;
    }

    private void SetupEndScreen()
    {
        foreach(EndScreenCollectable collectable in endScreenCollectables)
        {
            collectable.Init();
        }
        timeTakenCount.text = CalculateTime(statsTracker.timeInLevel);
        collectablesCount.text = statsTracker.collectiblesUnlocked.ToString();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Events.GameEvents.GamePaused?.Invoke();
        endScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    private string CalculateTime(float time)
    {
        if (time <= 0f) return "N/A";

        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        int milliseconds = Mathf.FloorToInt((time * 1000f) % 1000f);

        return $"{minutes:00}:{seconds:00}.{milliseconds:000}";
    }

    public void ExitLevel()
    {
        SceneManager.LoadScene("Menu");
    }
}
