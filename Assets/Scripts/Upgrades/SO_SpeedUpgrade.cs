using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Speed/SpeedUpgrade")]
public class SO_SpeedUpgrade : SO_UpgradeData
{
    public int damagePerTick;
    public float timePerTick;
    public float DotDuration;

    public SO_Buff speedBuff;
    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Move playerMove = player.GetComponent<Move>();

        playerMove.playerStatsHandler.statsHandler.ApplyBuff(playerMove.playerStatsHandler.activeBuffs, speedBuff);

        if(player.TryGetComponent<DOT>(out DOT dot))
        {
            dot.InitBleed(damagePerTick, timePerTick, DotDuration);
        }
    }
}
