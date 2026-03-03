using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] Image fadeImage;
    [SerializeField] MMF_Player fadeFeedback;
    [SerializeField] MenuTitle menuTitle;
    [SerializeField] WarningScreen warningScreen;
    [SerializeField] GameObject main;
    bool isTransitioning;

    private static bool hasShownWarning = false;

    private void Start()
    {
        if (!hasShownWarning)
        {
            hasShownWarning = true;
            StartCoroutine(StartRoutine());
        }
        else
        {
            Init();
        }
    }

    private void Init()
    {
        main.SetActive(true);
        menuTitle.Init();
    }
    
    private IEnumerator StartRoutine()
    {
        warningScreen.Init();
        yield return new WaitForSeconds(5f);
        warningScreen.End();
        Init();
    }

    public void LoadScene(string sceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    public void QuitGame()
    {
        if (isTransitioning) return;
        StartCoroutine(QuitRoutine());
    }

    IEnumerator LoadSceneRoutine(string sceneName)
    {
        isTransitioning = true;
        yield return FadeOut();
        SceneManager.LoadScene(sceneName);
    }

    IEnumerator QuitRoutine()
    {
        isTransitioning = true;
        yield return FadeOut();
        Application.Quit();
    }

    IEnumerator FadeOut()
    {
        fadeImage.gameObject.SetActive(true);
        fadeFeedback.PlayFeedbacks();
        yield return StartCoroutine(fadeFeedback.PlayFeedbacksCoroutine(transform.position,1f,false));
    }
}
