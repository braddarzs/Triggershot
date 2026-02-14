using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Health/Heal")]
public class SO_Heal : SO_UpgradeData
{

    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        HealthComponent playerHealth = player.GetComponent<HealthComponent>();

        playerHealth.ChangeHealth((playerHealth.MaxHealth / 2));
    }
}

