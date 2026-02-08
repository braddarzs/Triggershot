using UnityEngine;
using UnityEngine.Rendering;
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

        float newDamage = bulletHandler.baseDamage * damageMultipler;

       bulletHandler.baseDamage = Mathf.RoundToInt(newDamage);

    }
}
