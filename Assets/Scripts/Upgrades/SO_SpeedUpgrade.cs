using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Speed/SpeedUpgrade")]
public class SO_SpeedUpgrade : SO_UpgradeData
{
    public float speedMultiplierIncrease;
    public int damagePerTick;
    public float timePerTick;
    public float DotDuration;
    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Move playerMove = player.GetComponent<Move>();

        playerMove.moveSpeed *= speedMultiplierIncrease;

        if(player.TryGetComponent<DOT>(out DOT dot))
        {
            dot.InitBleed(damagePerTick, timePerTick, DotDuration);
        }
    }
}
