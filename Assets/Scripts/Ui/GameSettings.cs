using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.LowLevel;
using UnityEngine.UI;

public class GameSettings : MonoBehaviour
{

    [SerializeField] Slider fovSlider;

    private void Start()
    {
        fovSlider.value = ES3.Load<int>("FOV", 90);
    }


    public void ChangeFOV(float newFov)
    {
        ES3.Save<int>("FOV", (int)newFov);
    }


}
