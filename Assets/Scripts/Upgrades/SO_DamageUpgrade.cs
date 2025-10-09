using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Damage/DamageUpgrade")]
public class SO_DamageUpgrade : SO_UpgradeData
{
    public string gunTag;
    public float damageScaleIncrease;
    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag(gunTag);
        GunHandler gunHandler = gun.GetComponent<GunHandler>();

        gunHandler.damage = Mathf.RoundToInt(gunHandler.damage * damageScaleIncrease);

        Events.GameEvents.AddVolume?.Invoke(visuals, priority);
    }
}
