using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Gadgets/Steroids")]
public class SO_SteroidsUpgrade : SO_UpgradeData
{
    public bool changeSelfDamage;
    public int selfDamageIncrement;
    public float selfDamageMultiplier;
    public bool changeCooldown;
    public int cooldownIncrement;
    public float cooldownMultiplier;

    public bool changePlayerBuff;
    public SO_PlayerBuff steroidsPlayerBuff;
    public bool changeWeaponBuff;
    public SO_WeaponBuff steroidsWeaponBuff;


    public override void ApplyUpgrade()
    {
        Abilities playerAbilities = Events.UpgradeEvents.GetPlayerAbilities?.Invoke();

        foreach (MonoBehaviour ability in playerAbilities.abilities)
        {
            if (ability is SteroidsGadget steroids)
            {
                if (changeSelfDamage)
                {
                    steroids.selfDamage += selfDamageIncrement;
                    steroids.selfDamage = (int)(steroids.selfDamage * selfDamageMultiplier);
                }

                if (changeCooldown)
                {
                    steroids.cooldownLength += cooldownIncrement;
                    steroids.cooldownLength *= cooldownMultiplier;
                }

                if (changePlayerBuff)
                {
                    steroids.steroidsPlayerBuffs.Add(steroidsPlayerBuff);
                }

                if (changeWeaponBuff)
                {
                    steroids.steroidsWeaponBuffs.Add(steroidsWeaponBuff);
                }

                return;
            }
        }
    }
}
