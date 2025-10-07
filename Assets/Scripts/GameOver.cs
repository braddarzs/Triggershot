using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    private void Start()
    {
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Events.GameEvents.GamePaused?.Invoke();
        Events.SoundEvents.AdjustMusic?.Invoke(0.25f, 0.5f);
    }

    public void Restart()
    {
        SceneManager.LoadScene("Main");
    }

    public void Exit()
    {
        SceneManager.LoadScene("Menu");
    }
}
