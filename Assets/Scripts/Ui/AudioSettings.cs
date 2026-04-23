using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.LowLevel;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{

    [SerializeField] Slider musicSlider;
    [SerializeField] Slider SFXSlider;

    private void Start()
    {
        musicSlider.value = ES3.Load<float>("Music", 1f);
        SFXSlider.value = ES3.Load<float>("SFX", 1f);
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

}
