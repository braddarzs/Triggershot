using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Story()
    {
        SceneManager.LoadScene("SelectScreen");
    }

    public void Endless()
    {
        SceneManager.LoadScene("Endless");
    }

    public void Settings()
    {
        print("Settings");

    }

    public void Exit()
    {
        Application.Quit();
    }
}
