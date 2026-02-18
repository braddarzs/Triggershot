using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Health/Heal")]
public class SO_Heal : SO_UpgradeData
{
    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        HealthComponent playerHealth = player.GetComponent<HealthComponent>();
        PlayerStatsHandler playerStatsHandler = player.GetComponent<PlayerStatsHandler>();

        playerHealth.ChangeHealth(Convert.ToInt32(playerStatsHandler.FinalMaxHealth / 2));
    }
}