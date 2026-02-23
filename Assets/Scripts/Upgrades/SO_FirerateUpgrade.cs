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


        GameObject globalVolume = GameObject.FindGameObjectWithTag("GlobalVolume");

        if (globalVolume.TryGetComponent<Volume>(out Volume volume))
        {
            VolumeProfile profile = volume.profile;

            if (profile.TryGet<DepthOfField>(out DepthOfField depthOfField))
            {
                depthOfField.active = true;

                depthOfField.focusDistance.value = 11.43f;

                depthOfField.aperture.value = 5.6f;
            }
        }
    }
}
