using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Damage/DamageUpgrade")]
public class SO_DamageUpgrade : SO_UpgradeData
{

    public float damageScaleIncrease;

    public override void ApplyUpgrade()
    {
        GameObject gun = GameObject.FindGameObjectWithTag("Primary");
        GunHandler gunHandler = gun.GetComponent<GunHandler>();

        gunHandler.damage = Mathf.RoundToInt(gunHandler.damage * damageScaleIncrease);

        Debug.Log("New damage is: " + gunHandler.damage);
    }
}
