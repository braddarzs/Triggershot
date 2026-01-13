using MoreMountains.Feedbacks;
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
        sensitivitySlider.value = .5f;
    }

    public void ChangeSensitivity(float newSensitivity)
    {
        playerLook.sensitivity = newSensitivity;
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
