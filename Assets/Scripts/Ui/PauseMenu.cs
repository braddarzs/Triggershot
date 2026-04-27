using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : Menu
{
    public InputActionReference EscapeAction;
    [SerializeField] Menu settingsMenu;

    [SerializeField] MenuTitle pauseTitle;

    private void OnEnable()
    {
        EscapeAction.action.performed += OpenMenuCtx;
    }

    private void OnDisable()
    {
        EscapeAction.action.performed -= OpenMenuCtx;
    }

    public override void OnOpen()
    {
        Time.timeScale = 0f;

        pauseTitle.Init();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        AudioSource musicSource = GameObject.FindGameObjectWithTag("MusicManager").GetComponent<AudioSource>();
        musicSource.pitch -= .1f;
        Events.GameEvents.GamePaused?.Invoke();
    }

    public override void OnClose()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        AudioSource musicSource = GameObject.FindGameObjectWithTag("MusicManager").GetComponent<AudioSource>();
        musicSource.pitch += .1f;
        Events.GameEvents.GameResumed?.Invoke();
    }

    public void Resume()
    {
        Events.UIEvents.CloseMenu?.Invoke();
        menuOpen = false;
        mainCanvas.SetActive(false);
        OnClose();
    }

    public void Settings()
    {
        OpenMenu();
        settingsMenu.OpenMenu();
    }

    public void ExitToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

}
