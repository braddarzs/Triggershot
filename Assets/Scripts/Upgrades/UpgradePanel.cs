using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradePanel : MonoBehaviour
{
    public SO_UpgradeData upgrade;
    [SerializeField] TMP_Text upgradeName;
    [SerializeField] TMP_Text upgradeDescription;
    [SerializeField] Image upgradeImage;
    [SerializeField] Image bg;

    public void SetupPanel(SO_UpgradeData upgradeData)
    {
        upgradeName.text = upgradeData.upgradeName;
        upgradeDescription.text = upgradeData.upgradeDescription;
        upgradeImage.sprite = upgradeData.upgradeImage;
        bg.color = upgradeData.upgradeColour;
        upgrade = upgradeData;
    }

    public void UpgradeSelected()
    {
        Events.UpgradeEvents.UpgradeChosen?.Invoke(upgrade);
    }
}
