using System;
using TMPro;
using UnityEngine;

public class IntelPanel : MonoBehaviour
{
    [SerializeField] TMP_Text intelText;

    private void OnEnable()
    {
        Events.PlayerEvents.IncrementIntel += UpdateIntel;
    }

    private void OnDisable()
    {
        Events.PlayerEvents.IncrementIntel -= UpdateIntel;
    }

    private void UpdateIntel(int intelIncrement)
    { 
        intelText.text = (Convert.ToInt16(intelText.text) + intelIncrement).ToString();
    }
}
