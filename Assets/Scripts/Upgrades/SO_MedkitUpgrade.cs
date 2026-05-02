using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Gadgets/Medkit")]
public class SO_MedkitUpgrade : SO_UpgradeData
{
    public bool changeCooldown;
    public float cooldownIncrement;
    public float cooldownMultiplier;
    public bool changeHeal;
    public int healIncrement;
    public float healMultiplier;

    public override void ApplyUpgrade()
    {
        Abilities playerAbilities = Events.UpgradeEvents.GetPlayerAbilities?.Invoke();

        foreach (MonoBehaviour ability in playerAbilities.abilities)
        {
            if (ability is MedkitGadget medkit)
            {

                if (changeHeal)
                {
                    medkit.medkitHeal += healIncrement;
                    medkit.medkitHeal = Mathf.CeilToInt(medkit.medkitHeal * healMultiplier);
                }

                if (changeCooldown)
                {
                    medkit.cooldownLength += cooldownIncrement;
                    medkit.cooldownLength = Mathf.CeilToInt(medkit.cooldownLength * healMultiplier);
                }

                return;
            }
        }
    }
}
