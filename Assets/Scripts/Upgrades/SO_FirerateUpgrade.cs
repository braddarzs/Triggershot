using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Firerate/FirerateUpgrade")]
public class SO_FirerateUpgrade : SO_UpgradeData
{
    public string gunTag;
    public float firerateIncrease;
    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag(gunTag);
        GunHandler gunHandler = gun.GetComponent<GunHandler>();

        gunHandler.shotCooldown = gunHandler.shotCooldown -= firerateIncrease;

        Events.GameEvents.AddVolume?.Invoke(visuals, priority);
    }
}
