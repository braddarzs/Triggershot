using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using System.Diagnostics.Contracts;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsMenu : Menu
{
    public InputActionReference EscapeAction;
    [SerializeField] Look playerLook;
    [SerializeField] SoundManager soundManager;

    [SerializeField] Slider sensitivitySlider;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider SFXSlider;

    [SerializeField] PauseMenu pauseMenu;

    [SerializeField] GameObject[] settingsTabs;

    private void OnEnable()
    {
        EscapeAction.action.performed += ExitButton;
    }

    private void OnDisable()
    {
        EscapeAction.action.performed -= ExitButton;
    }

    public override void OnOpen()
    {
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Events.GameEvents.GamePaused?.Invoke();
    }

    public override void OnClose()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Events.GameEvents.GameResumed?.Invoke();
    }

    public void ChangeSettingsTab(GameObject tabToOpen)
    {
        foreach(GameObject tab in settingsTabs)
        {
            tab.SetActive(false);
        }
        tabToOpen.SetActive(true);
    }

    public void ExitButton(InputAction.CallbackContext ctx)
    {
        if (!menuOpen) return;
        OpenMenu();
    }

    public void Exit()
    {
        OpenMenu();
        pauseMenu.OpenMenu();
    }
}
