using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Speed/SpeedUpgrade")]
public class SO_SpeedUpgrade : SO_UpgradeData
{
    public float speedIncrementIncrease;
    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Move playerMove = player.GetComponent<Move>();

        playerMove.moveSpeed += speedIncrementIncrease;

        Events.GameEvents.AddVolume?.Invoke(visuals,priority);
    }
}
