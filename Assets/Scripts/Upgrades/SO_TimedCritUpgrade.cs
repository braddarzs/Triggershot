using System.Drawing;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Crit/TimedCrit")]
public class SO_TimedCritUpgrade : SO_UpgradeData
{
    public SO_Buff timedCritBuff;
    public SO_Buff timedCritDebuff;
    public float timeBetweenCrit;

    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");

        player.AddComponent<TimedCrit>().Init(gun, timeBetweenCrit, timedCritBuff);

        WeaponHandler weaponHandler = gun.GetComponent<WeaponHandler>();
        weaponHandler.statsHandler.ApplyBuff(weaponHandler.activeBuffs, timedCritDebuff);
    }
}

