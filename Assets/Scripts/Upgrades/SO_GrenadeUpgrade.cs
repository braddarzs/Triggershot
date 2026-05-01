using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Gadgets/Grenade")]
public class SO_GrenadeUpgrade : SO_UpgradeData
{
    public bool changeDamage;
    public int damageIncrement;
    public float damageMultiplier;
    public bool changeRange;
    public int rangeIncrement;
    public float rangeMultiplier;
    public bool changeBounces;
    public int bouncesIncrement;

    public override void ApplyUpgrade()
    {
        Abilities playerAbilities = Events.UpgradeEvents.GetPlayerAbilities?.Invoke();

        foreach (MonoBehaviour ability in playerAbilities.abilities)
        {
            if (ability is GrenadeGadget grenade)
            {

                if (changeDamage)
                {
                    grenade.explosiveDamage += damageIncrement;
                    grenade.explosiveDamage = Mathf.CeilToInt(grenade.explosiveDamage * damageMultiplier);
                }

                if (changeRange)
                {
                    grenade.explosiveRange += rangeIncrement;
                    grenade.explosiveRange = Mathf.CeilToInt(grenade.explosiveRange * rangeMultiplier);
                }

                if (changeBounces)
                {
                    grenade.bounces += bouncesIncrement;
                }
                return;
            }
        }
    }
}
