using System.Drawing;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Speed/TurtleUpgrade")]
public class SO_TurtleUpgrade : SO_UpgradeData
{
    public SO_Buff stationaryPlayerBuff;
    public SO_Buff stationaryWeaponBuff;
    public float timeBeforeTurtle;

    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        player.AddComponent<TurtleUpgrade>().Init(player,timeBeforeTurtle,stationaryPlayerBuff,stationaryWeaponBuff);
    }
}

