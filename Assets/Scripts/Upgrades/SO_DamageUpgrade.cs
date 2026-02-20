using System.Drawing;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Rendering.DebugUI;

[CreateAssetMenu(menuName = "Upgrades/Damage/DamageUpgrade")]
public class SO_DamageUpgrade : SO_UpgradeData
{
    [Header("Values")]
    public SO_WeaponBuff buff;
    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");
        WeaponHandler weaponHandler = gun.GetComponent<WeaponHandler>();

        weaponHandler.statsHandler.ApplyBuff(weaponHandler.activeBuffs, buff);

        GameObject globalVolume = GameObject.FindGameObjectWithTag("GlobalVolume");

        if(globalVolume.TryGetComponent<Volume>(out Volume volume))
        {
            VolumeProfile profile = volume.profile;

            if (profile.TryGet<FilmGrain>(out FilmGrain filmGrain))
            {
                filmGrain.active = true;

                filmGrain.type.value = FilmGrainLookup.Medium1;

                filmGrain.intensity.overrideState = true;
                filmGrain.intensity.value += 0.5f;

                filmGrain.response.overrideState = true;
                filmGrain.response.value += 0.5f;
            }
        }
    }
}

