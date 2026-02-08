using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Firerate/FirerateUpgrade")]
public class SO_FirerateUpgrade : SO_UpgradeData
{
    [Header("Values")]
    public float firerateMultiplier;
    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");
        GunHandler gunHandler = gun.GetComponent<GunHandler>();

        gunHandler.shotCooldown = gunHandler.shotCooldown *= firerateMultiplier;

    }
}
