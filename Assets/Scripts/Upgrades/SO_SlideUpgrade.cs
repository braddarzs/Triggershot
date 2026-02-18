using System.Drawing;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Speed/SlideUpgrade")]
public class SO_SlideUpgrade : SO_UpgradeData
{
    public float slideSpeedMultiplierIncrease;

    public float slideControlMultiplierIncrease;

    public SO_PlayerBuff slideBuff;
    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerStatsHandler playerStatsHandler = player.GetComponent<PlayerStatsHandler>();

        /*
        playerStatsHandler.slideForce *= slideSpeedMultiplierIncrease;
        playerSlide.slideMaxSpeed *= slideSpeedMultiplierIncrease;
        playerSlide.slideSteerStrength *= slideControlMultiplierIncrease;
        */

    }


}

