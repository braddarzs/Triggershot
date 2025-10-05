using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UpgradePanel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public SO_UpgradeData upgrade;
    [SerializeField] TMP_Text upgradeName;
    [SerializeField] TMP_Text upgradeDescription;
    [SerializeField] TMP_Text upgradeRarity;
    [SerializeField] Image upgradeImage;
    [SerializeField] Image bg;

    private Color GetRarityColour(SO_UpgradeData upgradeData)
    {
        switch (upgradeData.upgradeRarity)
        {
            case Rarity.Common: return new Color(0.9019608f, 0.9019608f, 0.9019608f);

            case Rarity.Rare: return new Color(0.2588235f, 0.6431373f, 0.9607843f);

            case Rarity.Legendary: return new Color(0.9607843f, 0.9372549f, 0.2588235f);

            default: return Color.white;
        }
    }


    public void SetupPanel(SO_UpgradeData upgradeData)
    {
        upgradeName.text = upgradeData.upgradeName;
        upgradeDescription.text = upgradeData.upgradeDescription;
        upgradeImage.sprite = upgradeData.upgradeImage;
        upgradeRarity.text = upgradeData.upgradeRarity.ToString();
        upgradeRarity.color = GetRarityColour(upgradeData);
        upgrade = upgradeData;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Mouse entered!");
        gameObject.transform.localScale = gameObject.transform.localScale * 1.1f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("Mouse exited!");
        gameObject.transform.localScale = gameObject.transform.localScale / 1.1f;
    }

    public void UpgradeSelected()
    {
        Events.UpgradeEvents.UpgradeChosen?.Invoke(upgrade);
    }
}
