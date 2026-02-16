using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Bullets/SplitShot")]
public class SO_SplitShotUpgrade : SO_UpgradeData
{
    public int splitAmount;
    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");
        BulletHandler bulletHandler = gun.GetComponent<BulletHandler>();

        //bulletHandler.splitMax += splitAmount;

    }
}
