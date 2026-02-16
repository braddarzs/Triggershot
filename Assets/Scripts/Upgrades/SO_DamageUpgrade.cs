using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Rendering.DebugUI;

[CreateAssetMenu(menuName = "Upgrades/Damage/DamageUpgrade")]
public class SO_DamageUpgrade : SO_UpgradeData
{
    [Header("Values")]
    [Tooltip("e.g 1.2 = 120%")]
    public float damageMultipler;
    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");
        BulletHandler bulletHandler = gun.GetComponent<BulletHandler>();

        //float newDamage = bulletHandler.baseDamage * damageMultipler;

        //bulletHandler.baseDamage = Mathf.RoundToInt(newDamage);

        //Debug.Log(newDamage);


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
