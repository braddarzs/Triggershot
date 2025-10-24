using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WeaponSelect : MonoBehaviour
{
    private string levelToLoad = string.Empty;
    [SerializeField] GameObject bg;
    [SerializeField] GameObject main;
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
        levelToLoad = level;
    }

    public void OnWeaponSelect(int weaponID)
    {
        ES3.Save("WeaponID",weaponID);
        SceneManager.LoadScene(levelToLoad);
    }

}
