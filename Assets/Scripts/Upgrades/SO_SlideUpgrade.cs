using System.Drawing;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Speed/SlideUpgrade")]
public class SO_SlideUpgrade : SO_UpgradeData
{
    public float slideSpeedMultiplierIncrease;

    public float slideControlMultiplierIncrease;
    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Slide playerSlide = player.GetComponent<Slide>();

        playerSlide.slideForce *= slideSpeedMultiplierIncrease;
        playerSlide.slideMaxSpeed *= slideSpeedMultiplierIncrease;
        playerSlide.slideSteerStrength *= slideControlMultiplierIncrease;

    }


}

