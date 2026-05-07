using UnityEngine;

public class GameLoad : MonoBehaviour
{
    private void Start()
    {
        LoadResolution();
        LoadFPS();
    }

    private void LoadResolution()
    {
        int width = ES3.Load("ResolutionWidth", Screen.currentResolution.width);
        int height = ES3.Load("ResolutionHeight", Screen.currentResolution.height);

        if (width < 800 || height < 600)
        {
            width = Screen.currentResolution.width;
            height = Screen.currentResolution.height;

            ES3.Save("ResolutionWidth", width);
            ES3.Save("ResolutionHeight", height);
        }

        Screen.SetResolution(width, height, FullScreenMode.FullScreenWindow);
    }

    private void LoadFPS()
    {
        int savedFPSIndex = ES3.Load("FPSIndex", 4);

        switch (savedFPSIndex)
        {
            case 0:
                Application.targetFrameRate = 30;
                break;

            case 1:
                Application.targetFrameRate = 60;
                break;

            case 2:
                Application.targetFrameRate = 120;
                break;

            case 3:
                Application.targetFrameRate = 144;
                break;

            case 4:
                Application.targetFrameRate = -1;
                break;

            default:
                Application.targetFrameRate = -1;
                ES3.Save("FPSIndex", 4);
                break;
        }
    }
}