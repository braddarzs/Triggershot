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

public class ControlsSettings : MonoBehaviour
{

    [SerializeField] Slider sensitivitySlider;
    private Look playerLook;

    private void Start()
    {
        sensitivitySlider.value = ES3.Load<float>("Sensitivity", 1f);
        playerLook = GameObject.Find("Player").GetComponent<Look>();
    }


    public void ChangeSensitivity(float newSensitivity)
    {
        ES3.Save<float>("Sensitivity", newSensitivity);
        playerLook.sensitivity = newSensitivity;
    }

}
