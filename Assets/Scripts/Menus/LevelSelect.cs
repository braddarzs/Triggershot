using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class LevelSelect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] WeaponSelect weaponSelect;
    [SerializeField] GameObject fadeImageObject;

    [SerializeField] IntroVideo introVideo;


    [Header("To Initialize")]

    [SerializeField] MenuTitle menuTitle;


    [Header("Feedbacks")]

    [SerializeField] MMF_Player fadeInFeedback;
    [SerializeField] MMF_Player fadeOutFeedback;

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private void Start()
    {
        introVideo.PlayVideo();

        menuTitle.Init();

    }

    public void CloseLevelSelect()
    {
        StopAllCoroutines();
        fadeImageObject.SetActive(false);
        SceneManager.LoadScene("Menu");
    }

    public void LevelSelected(string level, MMF_Player casePlayer, MMF_Player weaponSelectFeedback, SelectScreenSO selectScreenSO)
    {
        casePlayer.PlayFeedbacks();
        StartCoroutine(WeaponSelectAnimation(level,casePlayer, weaponSelectFeedback,selectScreenSO));
    }

    private IEnumerator WeaponSelectAnimation(string level, MMF_Player casePlayer, MMF_Player weaponSelectFeedback, SelectScreenSO selectScreenSO)
    {

        casePlayer.PlayFeedbacks();

        fadeImageObject.SetActive(true);
        yield return StartCoroutine(fadeInFeedback.PlayFeedbacksCoroutine(transform.position, 1f, false));

        weaponSelectFeedback.PlayFeedbacks();

        weaponSelect.Init(level,selectScreenSO);
        yield return StartCoroutine(fadeOutFeedback.PlayFeedbacksCoroutine(transform.position, 1f, false));
        fadeImageObject.SetActive(false);

    }

    
}
