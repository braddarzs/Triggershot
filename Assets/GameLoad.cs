using UnityEngine;
using UnityEngine.InputSystem;

public class GameLoad : MonoBehaviour
{
    [SerializeField] Material accessibilityMaterial;
    private void Start()
    {
        LoadAccessibility();
        LoadResolution();
        LoadFPS();
    }

    private void LoadAccessibility()
    {
        if (accessibilityMaterial == null) return;

        float gamma = ES3.Load<float>("Gamma", 1f);
        gamma = Mathf.Clamp(gamma, 0.5f, 2.5f);

        accessibilityMaterial.SetFloat("_Gamma", gamma);

        int colourblindMode = ES3.Load<int>("ColourblindMode", 0);
        colourblindMode = Mathf.Clamp(colourblindMode, 0, 3);

        accessibilityMaterial.SetFloat("_Mode", colourblindMode);
        accessibilityMaterial.SetFloat("_Intensity", colourblindMode == 0 ? 0f : 1f);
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