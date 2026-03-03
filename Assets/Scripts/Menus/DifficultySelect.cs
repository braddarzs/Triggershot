using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class DifficultySelect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject fadeImageObject;


    [Header("To Initialize")]
    [SerializeField] MenuTitle menuTitle;
    [SerializeField] GameObject main;


    [Header("Feedbacks")]
    [SerializeField] MMF_Player fadeInFeedback;
    [SerializeField] MMF_Player fadeOutFeedback;

    private string levelToLoad;

    public void Init(string level)
    {
        levelToLoad = level;
        main.SetActive(true);
        menuTitle.Init();
    }

    public void LevelSelected(string level)
    {
        StartCoroutine(StartGameRoutine(level));    
    }

    private IEnumerator StartGameRoutine(string level)
    {
        fadeImageObject.SetActive(true);
        fadeInFeedback.PlayFeedbacks();
        yield return StartCoroutine(fadeInFeedback.PlayFeedbacksCoroutine(transform.position, 1f, false));
        SceneManager.LoadScene(level);
    }

    public void OnDifficultySelected(int difficulty)
    {
        print("here");
        ES3.Save("Difficulty", difficulty);
        LevelSelected(levelToLoad);
    }
}
