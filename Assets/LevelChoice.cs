using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class LevelChoice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] MMF_Player hoverEnterFeedback;
    [SerializeField] MMF_Player hoverExitFeedback;
    [SerializeField] MMF_Player selectedFeedback;
    [SerializeField] MMF_Player weaponSelectFeedback;
    [SerializeField] LevelSelect levelSelect;
    [SerializeField] SelectScreenSO selectScreenSO;
    [SerializeField] GameObject fadeImageObject;
    [SerializeField] MMF_Player fadeInFeedback;
    public void OnPointerEnter(PointerEventData eventData)
    {
        hoverEnterFeedback.PlayFeedbacks();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hoverExitFeedback.PlayFeedbacks();
    }

    public void Selected(string level)
    {
        levelSelect.LevelSelected(level, selectedFeedback, weaponSelectFeedback,selectScreenSO);
    }

    public void LoadScene(string level)
    {
        StartCoroutine(CaseOpen(level));
    }
    private IEnumerator CaseOpen(string level)
    {

        selectedFeedback.PlayFeedbacks();
        fadeImageObject.SetActive(true);
        yield return StartCoroutine(fadeInFeedback.PlayFeedbacksCoroutine(transform.position, 1f, false));
        SceneManager.LoadScene(level);
    }
}
