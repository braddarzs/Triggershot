using MoreMountains.Feedbacks;
using MoreMountains.Tools;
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


    private void Start()
    {
        sensitivitySlider.value = ES3.Load<float>("Sensitivity", 1f);
        musicSlider.value = ES3.Load<float>("Music",1f);
        SFXSlider.value = ES3.Load<float>("SFX",1f);
    }

    public void ChangeSFX(float newSFX)
    {
        ES3.Save<float>("SFX", SFXSlider.value);
        MMSoundManager.Instance.SetVolumeSfx(SFXSlider.value);
    }

    public void ChangeMusic(float newMusic)
    {
        ES3.Save<float>("Music", musicSlider.value);
        MMSoundManager.Instance.SetVolumeMusic(musicSlider.value);
    }

    public void ChangeSensitivity(float newSensitivity)
    {
        ES3.Save<float>("Sensitivity", newSensitivity);
        playerLook.sensitivity = newSensitivity;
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
