using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class WeaponSelect : MonoBehaviour
{
    private string levelToLoad = string.Empty;
    [SerializeField] GameObject bg;
    [SerializeField] GameObject main;
    [SerializeField] TMP_Text bestTimeCount;
    private void OnEnable()
    {
        Events.UIEvents.LevelSelected += OnLevelSelect;
    }

    private void OnDisable()
    {
        Events.UIEvents.LevelSelected -= OnLevelSelect;
    }

    private void OnLevelSelect(string level)
    {
        print("here");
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

        //int milliseconds = Mathf.FloorToInt((time * 1000f) % 1000f);

        return $"{minutes:00}M{seconds:00}S";
    }

    public void OnWeaponSelect(int weaponID)
    {
        ES3.Save("WeaponID",weaponID);
    }
    public void OnGadgetSelect(int gadgetID)
    {
        ES3.Save("GadgetID", gadgetID);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(levelToLoad);
    }
}
