using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Health/HealthUpgrade")]
public class SO_HealthUpgrade : SO_UpgradeData
{
    public int maxHealthIncrease;

    public SO_Buff buff;
    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if(player.TryGetComponent<HealthComponent>(out HealthComponent healthComponent) && player.TryGetComponent<Move>(out Move move))
        {
            healthComponent.ChangeHealth(maxHealthIncrease);
            move.playerStatsHandler.statsHandler.ApplyBuff(move.playerStatsHandler.activeBuffs, buff);

        }

        


    }
}
