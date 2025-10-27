using TMPro;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WeaponSelect : MonoBehaviour
{
    private string levelToLoad = string.Empty;
    [SerializeField] GameObject bg;
    [SerializeField] GameObject main;
    [SerializeField] TMP_Text bestTimeCount;
    private void OnEnable()
    {
        Events.UiEvents.LevelSelected += OnLevelSelect;
    }

    private void OnDisable()
    {
        Events.UiEvents.LevelSelected -= OnLevelSelect;
    }

    private void OnLevelSelect(string level)
    {
        bg.SetActive(true);
        main.SetActive(true);

        bestTimeCount.text = CalculateTime(ES3.Load("C1_BestTime",0f));

        levelToLoad = level;
    }

    private string CalculateTime(float time)
    {
        if (time <= 0f) return "N/A";

        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        int milliseconds = Mathf.FloorToInt((time * 1000f) % 1000f);

        return $"{minutes:00}:{seconds:00}.{milliseconds:000}";
    }

    public void OnWeaponSelect(int weaponID)
    {
        ES3.Save("WeaponID",weaponID);
        SceneManager.LoadScene(levelToLoad);
    }

}
