using MoreMountains.Feedbacks;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UpgradePanel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public SO_UpgradeData upgrade;
    [SerializeField] TMP_Text upgradeDescription;
    //[SerializeField] TMP_Text upgradeRarity;
    [SerializeField] Image upgradeImage;
    [SerializeField] Image upgradeBackgroundImage;
    [SerializeField] UpgradeBackgroundIcon upgradeBackgroundIcon;
    [SerializeField] Image bg;

    [Header("Feedbacks")]

    [SerializeField] MMF_Player hoverEnterFeedback;
    [SerializeField] MMF_Player hoverExitFeedback;
    [SerializeField] MMF_Player selectedFeedback;
    [SerializeField] MMF_Player commonFeedback;
    [SerializeField] MMF_Player rareFeedback;
    [SerializeField] MMF_Player legendaryFeedback;

    public bool canHover = false;
    private bool upgradeChosen = false;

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

    private MMF_Player GetRarityAnimation(SO_UpgradeData upgradeData)
    {
        switch (upgradeData.upgradeRarity)
        {
            case Rarity.Common: return commonFeedback;

            case Rarity.Rare: return rareFeedback;

            case Rarity.Legendary: return legendaryFeedback;

            default: return commonFeedback;
        }
    }

    public void SetupPanel(SO_UpgradeData upgradeData)
    {
        upgradeChosen = false;
        upgradeDescription.text = upgradeData.upgradeDescription;
        upgradeImage.sprite = upgradeData.upgradeImage;
        upgradeBackgroundIcon.Init(upgradeData);
        MMF_Player rarityFeedback = GetRarityAnimation(upgradeData);
        rarityFeedback.PlayFeedbacks();

        upgrade = upgradeData;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!canHover) return;
        hoverEnterFeedback.PlayFeedbacks();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!canHover) return;

        hoverExitFeedback.PlayFeedbacks();
    }


    public void UpgradeSelected()
    {
        if (upgradeChosen) return;
        upgradeChosen = true;
        Events.UpgradeEvents.UpgradeChosen?.Invoke(upgrade);
    }
}
