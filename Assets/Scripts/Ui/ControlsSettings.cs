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
        GameObject player = GameObject.Find("Player");
        if (player == null) return;
        playerLook = player.GetComponent<Look>();
    }


    public void ChangeSensitivity(float newSensitivity)
    {
        ES3.Save<float>("Sensitivity", newSensitivity);
        if (playerLook == null) return;
        playerLook.sensitivity = newSensitivity;
    }

}
