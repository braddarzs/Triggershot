using UnityEngine;

public class GameLoad : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Resolution[] resolutions;

    private void Start()
    {
        resolutions = Screen.resolutions;

        int defaultIndex = resolutions.Length - 1;

        int savedIndex = ES3.Load("ResolutionIndex", -1);

        bool isInvalid =
            savedIndex < 0 ||
            savedIndex >= resolutions.Length ||
            resolutions[savedIndex].width < 800;

        if (isInvalid)
        {
            savedIndex = defaultIndex;
            ES3.Save("ResolutionIndex", savedIndex);
        }

        Resolution res = resolutions[savedIndex];
        Screen.SetResolution(res.width, res.height, FullScreenMode.FullScreenWindow);

        int fps = ES3.Load("FramesPerSecond", 60);
        Application.targetFrameRate = fps;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
