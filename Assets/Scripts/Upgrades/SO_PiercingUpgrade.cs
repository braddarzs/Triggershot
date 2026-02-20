using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Bullets/Pierce")]
public class SO_PiercingUpgrade : SO_UpgradeData
{
    public int pieceTargetsIncrease;
    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag("Weapon");
        BulletHandler bulletHandler = gun.GetComponent<BulletHandler>();

       // bulletHandler.pierceMax += pieceTargetsIncrease;

    }
}
