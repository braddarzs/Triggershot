using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class AccessibilitySettings : MonoBehaviour
{
    [Header("URP Full Screen Material")]
    [SerializeField] private Material accessibilityMaterial;

    [Header("Colourblind Settings")]
    [SerializeField] private TMP_Dropdown colourblindDropdown;

    [Header("Gamma Settings")]
    [SerializeField] private Slider gammaSlider;
    [SerializeField] private TMP_Text gammaValueText;

    [Header("Effects Settings")]
    [SerializeField] private Toggle effectsToggle;

    [Header("Gamma Range")]
    [SerializeField] private float minGamma = 0.5f;
    [SerializeField] private float maxGamma = 2.5f;
    [SerializeField] private float defaultGamma = 1f;

    private const string ColourblindModeKey = "ColourblindMode";
    private const string GammaKey = "Gamma";
    private const string EffectsKey = "EffectsEnabled";

    private void Start()
    {
        SetupColourblindDropdown();
        SetupGammaSlider();

        LoadSettings();

    }

    private void SetupColourblindDropdown()
    {
        if (colourblindDropdown == null) return;

        colourblindDropdown.ClearOptions();

        colourblindDropdown.AddOptions(new System.Collections.Generic.List<string>
        {
            "Off",
            "Protanopia",
            "Deuteranopia",
            "Tritanopia"
        });
    }

    private void SetupGammaSlider()
    {
        if (gammaSlider == null) return;

        gammaSlider.minValue = minGamma;
        gammaSlider.maxValue = maxGamma;
        gammaSlider.wholeNumbers = false;
    }

    private void LoadSettings()
    {
        int savedColourblindMode = ES3.Load<int>(ColourblindModeKey,0);
        float savedGamma = ES3.Load<float>(GammaKey,1f);
        bool savedEffects = ES3.Load<bool>(EffectsKey,true);

        if (colourblindDropdown != null)
        {
            colourblindDropdown.value = savedColourblindMode;
            colourblindDropdown.RefreshShownValue();
        }

        if (gammaSlider != null)
        {
            gammaSlider.value = savedGamma;
        }

        if (effectsToggle != null)
        {
            effectsToggle.isOn = savedEffects;
        }

        ApplyColourblindMode(savedColourblindMode);
        ApplyGamma(savedGamma);
        ApplyEffects(savedEffects);
    }

    public void ApplyColourblindMode(int mode)
    {
        if (accessibilityMaterial == null) return;

        mode = Mathf.Clamp(mode, 0, 3);

        accessibilityMaterial.SetFloat("_Mode", mode);

        accessibilityMaterial.SetFloat("_Intensity", mode == 0 ? 0f : 1f);

        ES3.Save<int>(ColourblindModeKey, mode);
    }

    public void ApplyGamma(float gamma)
    {
        if (accessibilityMaterial == null) return;

        gamma = Mathf.Clamp(gamma, minGamma, maxGamma);

        accessibilityMaterial.SetFloat("_Gamma", gamma);

        if (gammaValueText != null)
        {
            gammaValueText.text = gamma.ToString("0.00");
        }

        ES3.Save<float>(GammaKey, gamma);
    }

    public void ApplyEffects(bool state)
    {
        GameObject effectsManager = GameObject.FindGameObjectWithTag("EffectsManager");
        if (effectsManager == null) return;

        foreach(Volume volume in effectsManager.GetComponent<PostProcessingManager>().volumes)
        {
            volume.enabled = state;
        }

        ES3.Save(EffectsKey, state);
    }

}