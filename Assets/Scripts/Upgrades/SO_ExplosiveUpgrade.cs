using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Bullets/Explosion")]
public class SO_ExplosiveUpgrade : SO_UpgradeData
{
    public SO_Buff buff;
    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");
        WeaponHandler weaponHandler = gun.GetComponent<WeaponHandler>();

        weaponHandler.statsHandler.ApplyBuff(weaponHandler.activeBuffs, buff);

    }
}
