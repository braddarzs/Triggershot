using System.Drawing;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Speed/SlideUpgrade")]
public class SO_SlideUpgrade : SO_UpgradeData
{

    public SO_PlayerBuff slideBuff;
    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerStatsHandler playerStatsHandler = player.GetComponent<PlayerStatsHandler>();

        playerStatsHandler.statsHandler.ApplyBuff(playerStatsHandler.activeBuffs, slideBuff);
    }


}

