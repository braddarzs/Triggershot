using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Speed/DashUpgrade")]
public class SO_DashUpgrade : SO_UpgradeData
{
    public SO_PlayerBuff dashBuff;
    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerStatsHandler playerStatsHandler = player.GetComponent<PlayerStatsHandler>();
        playerStatsHandler.statsHandler.ApplyBuff(playerStatsHandler.activeBuffs,dashBuff);

    }
}
