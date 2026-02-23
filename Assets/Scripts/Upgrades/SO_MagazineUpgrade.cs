using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Magazine/MagazineUpgrade")]
public class SO_MagazineUpgrade : SO_UpgradeData
{
    public SO_Buff magazineBuff;

    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");
        WeaponHandler weaponHandler = gun.GetComponent<WeaponHandler>();

        weaponHandler.statsHandler.ApplyBuff(weaponHandler.activeBuffs, magazineBuff);    

    }
}
