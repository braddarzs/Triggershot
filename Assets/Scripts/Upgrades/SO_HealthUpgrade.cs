using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Health/HealthUpgrade")]
public class SO_HealthUpgrade : SO_UpgradeData
{
    public int maxHealthIncrease;
    public float speedMultiplierIncrease;
    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if(player.TryGetComponent<HealthComponent>(out HealthComponent healthComponent) && player.TryGetComponent<Move>(out Move move))
        {
            healthComponent.ChangeMaxHealth(maxHealthIncrease);
            healthComponent.ChangeHealth(maxHealthIncrease);

            move.moveSpeed *= speedMultiplierIncrease;

        }

        


    }
}
