using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Health/HealthUpgrade")]
public class SO_HealthUpgrade : SO_UpgradeData
{
    public int maxHealthIncrease;
    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        HealthComponent playerHealth = player.GetComponent<HealthComponent>();

        playerHealth.ChangeMaxHealth(maxHealthIncrease);
        playerHealth.ChangeHealth(maxHealthIncrease);

        Events.GameEvents.AddVolume?.Invoke(visuals, priority);
    }
}
