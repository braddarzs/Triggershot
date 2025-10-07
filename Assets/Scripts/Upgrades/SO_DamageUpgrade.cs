using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Damage/DamageUpgrade")]
public class SO_DamageUpgrade : SO_UpgradeData
{
    public string gunTag;
    public float damageScaleIncrease;
    [SerializeField] GameObject globalVolumePrefab;
    [SerializeField] VolumeProfile visuals;
    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag(gunTag);
        GunHandler gunHandler = gun.GetComponent<GunHandler>();

        gunHandler.damage = Mathf.RoundToInt(gunHandler.damage * damageScaleIncrease);

        GameObject globalVolume = Instantiate(globalVolumePrefab);
        Volume volume = globalVolume.GetComponent<Volume>();
        volume.profile = visuals;

        Debug.Log("New damage is: " + gunHandler.damage);
    }
}
