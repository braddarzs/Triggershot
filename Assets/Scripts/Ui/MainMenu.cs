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
    bool isTransitioning;

    private void Start()
    {
        Init();
    }

    private void Init()
    {
        menuTitle.Init();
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
