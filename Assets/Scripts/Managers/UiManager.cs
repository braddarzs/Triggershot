using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    public InputActionReference EscapeAction;
    private GameObject menuOpen;

    public Image fadeImage;
    public MMF_Player fadeOutFeedback;

    private void Start()
    {
        Init();
    }

    public void Init()
    {
        StartCoroutine(FadeRoutine());
    }

    private void OnEnable()
    {
        Events.UIEvents.ActivateMenu += ActivateMenu;
        Events.UIEvents.CloseMenu += CloseMenu;
    }

    private void OnDisable()
    {
        Events.UIEvents.ActivateMenu -= ActivateMenu;
        Events.UIEvents.CloseMenu -= CloseMenu;
    }

    private bool ActivateMenu(GameObject menu)
    {
        if (menuOpen != null) return false;
        
        menuOpen = menu;

        return true;
    }

    private void CloseMenu()
    {
        if(menuOpen == null) return;
        menuOpen = null;
    }

    private IEnumerator FadeRoutine()
    {
        fadeImage.gameObject.SetActive(true);
        fadeOutFeedback.PlayFeedbacks();
        yield return StartCoroutine(fadeOutFeedback.PlayFeedbacksCoroutine(transform.position, 1f, false));
        fadeImage.gameObject.SetActive(false);
    }
}
