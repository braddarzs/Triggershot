using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradePanel : MonoBehaviour
{
    public Upgrade upgrade;
    [SerializeField] TMP_Text upgradeName;
    [SerializeField] Image bg;

    public void SetupPanel(SO_UpgradeData upgradeData)
    {
        upgradeName.text = upgradeData.upgradeName;
        bg.color = upgradeData.upgradeColour;
        upgrade = upgradeData.upgrade;
    }
}
