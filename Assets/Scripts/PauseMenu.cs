using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : Menu
{
    public InputActionReference EscapeAction;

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
        print("here");
        Time.timeScale = 0f;
        AudioListener.pause = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Events.GameEvents.GamePaused?.Invoke();
    }

    public override void OnClose()
    {
        print("here2");
        Time.timeScale = 1f;
        AudioListener.pause = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Events.GameEvents.GameResumed?.Invoke();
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
        print("settings!");
    }

    public void ExitToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

}
