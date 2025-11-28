using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Upgrades/Speed/SlideUpgrade")]
public class SO_SlideUpgrade : SO_UpgradeData
{
    public float slideIncrementIncrease;
    public override void ApplyUpgrade()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Slide playerSlide = player.GetComponent<Slide>();

        playerSlide.slideForce += slideIncrementIncrease;

    }
}
