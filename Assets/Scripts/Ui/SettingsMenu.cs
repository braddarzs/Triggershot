using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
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

    private void Start()
    {
        musicSlider.value = 1f;
        SFXSlider.value = 1f;
        sensitivitySlider.value = .5f;
    }

    public void ChangeSensitivity(float newSensitivity)
    {
        playerLook.sensitivity = newSensitivity;
    }

    public void ChangeSFXVolume()
    {
        soundManager.sfxVolume = SFXSlider.value;
    }

    public void ChangeMusicVolume()
    {
        soundManager.musicVolume = musicSlider.value;
    }

    public void ExitButton(InputAction.CallbackContext ctx)
    {
        Exit();
    }

    public void Exit()
    {
        pauseMenu.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }
}
