using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : Menu
{
    public InputActionReference EscapeAction;
    [SerializeField] GameObject settingsMenu;

    private void OnEnable()
    {
        EscapeAction.action.performed += OpenMenu;
    }

    private void OnDisable()
    {
        EscapeAction.action.performed -= OpenMenu;
    }

    public override void OnOpen()
    {
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Events.GameEvents.GamePaused?.Invoke();
        Events.SoundEvents.AdjustMusic?.Invoke(0.25f, 0.85f);
    }

    public override void OnClose()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Events.GameEvents.GameResumed?.Invoke();
        Events.SoundEvents.AdjustMusic?.Invoke(0.25f, 1f);
    }

    public void Resume()
    {
        Events.UiEvents.CloseMenu?.Invoke();
        menuOpen = false;
        mainCanvas.SetActive(false);
        OnClose();
    }

    public void Settings()
    {
        settingsMenu.SetActive(true);
        gameObject.SetActive(false);
    }

    public void ExitToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

}
