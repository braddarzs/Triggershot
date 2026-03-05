using System.Drawing;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.WSA;
using static UnityEngine.Rendering.DebugUI;

[CreateAssetMenu(menuName = "Upgrades/Default/WeaponBuff")]
public class SO_WeaponStatIncreaseUpgrade : SO_UpgradeData
{
    [Header("Values")]
    public SO_WeaponBuff buff;
    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");
        WeaponHandler weaponHandler = gun.GetComponent<WeaponHandler>();

        weaponHandler.statsHandler.ApplyBuff(weaponHandler.activeBuffs, buff);
    }
}


