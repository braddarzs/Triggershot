using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[CreateAssetMenu(menuName = "Upgrades/Firerate/FirerateUpgrade")]
public class SO_FirerateUpgrade : SO_UpgradeData
{
    [Header("Values")]
    [SerializeField] SO_Buff firerateBuff;
    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");
        WeaponHandler weaponHandler = gun.GetComponent<WeaponHandler>();

        weaponHandler.statsHandler.ApplyBuff(weaponHandler.activeBuffs, firerateBuff);


    }
}
