using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Bullets/Piercing")]
public class SO_PiercingBulletsUpgrade : SO_UpgradeData
{
    public GameObject piercingBulletPrefab;
    public int maxPierceTargets;

    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");
        GunHandler gunHandler = gun.GetComponent<GunHandler>();

        gunHandler.bulletPrefab = piercingBulletPrefab;

        Events.GameEvents.AddVolume?.Invoke(visuals, priority);
    }
}
