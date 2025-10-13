using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Magazine/MagazineUpgrade")]
public class SO_MagazineUpgrade : SO_UpgradeData
{
    public string gunTag;
    public int magazineIncrease;
    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag(gunTag);
        GunHandler gunHandler = gun.GetComponent<GunHandler>();

        gunHandler.magazineSize = gunHandler.magazineSize += magazineIncrease;
        Events.PlayerEvents.UpdateBullets?.Invoke(gunHandler.shotsInMagazine,gunHandler.magazineSize);

        Events.GameEvents.AddVolume?.Invoke(visuals, priority);
    }
}
