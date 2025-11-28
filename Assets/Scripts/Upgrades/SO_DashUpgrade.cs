using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Speed/DashUpgrade")]
public class SO_DashUpgrade : SO_UpgradeData
{
    public float dashIncrementDecrease;
    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Dash playerDash = player.GetComponent<Dash>();

        playerDash.dashCooldown -= dashIncrementDecrease;

    }
}
