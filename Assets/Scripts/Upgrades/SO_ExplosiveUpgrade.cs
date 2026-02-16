using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Bullets/Explosion")]
public class SO_ExplosiveUpgrade : SO_UpgradeData
{
    [SerializeField] float explosionRangeIncrease;
    [SerializeField] int explosionDamageIncrease;
    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");
        BulletHandler bulletHandler = gun.GetComponent<BulletHandler>();

        //bulletHandler.explosionRange += explosionRangeIncrease;
        //bulletHandler.explosionDamage += explosionDamageIncrease;

    }
}
