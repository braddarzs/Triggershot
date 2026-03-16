using MoreMountains.Feedbacks;
using System.Collections;
using System.Drawing;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeScreen : Menu
{

    [SerializeField] UpgradePanel[] upgradeChoicesPanel;
    [SerializeField] Image brainImage;
    public GameObject rerollButton;

    [SerializeField] Sprite[] brainDegredationSprites;


    [Header("Feedbacks")]
    [SerializeField] MMF_Player brainFeedback;
    [SerializeField] MMF_Player screenOpenFeedback;
    [SerializeField] MMF_Player screenCloseFeedback;

    private int brainSpriteIndex = 0;

    private void OnEnable()
    {
        Events.UpgradeEvents.UpgradeChosen += UpgradeSelected;
    }

    private void OnDisable()
    {
        Events.UpgradeEvents.UpgradeChosen -= UpgradeSelected;
    }

    public override void OnOpen()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Events.GameEvents.GamePaused?.Invoke();
    }

    public override void OnClose()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Events.GameEvents.GameResumed?.Invoke();
    }

    private IEnumerator ScreenOpenRoutine(SO_UpgradeData[] upgrades, int upgradesTaken)
    {
        OpenMenu();
        int upgradesTakenClamp = Mathf.Clamp(upgradesTaken, 0, 4);
        brainSpriteIndex = upgradesTakenClamp;
        brainImage.sprite = brainDegredationSprites[brainSpriteIndex];

        for (int i = 0; i < upgradeChoicesPanel.Length; i++)
        {
            upgradeChoicesPanel[i].gameObject.transform.Find("Panel").localScale = Vector3.zero;
        }

        screenOpenFeedback.PlayFeedbacks();

        for (int i = 0; i < upgradeChoicesPanel.Length; i++)
        {
            yield return new WaitForSecondsRealtime(.4f);
            upgradeChoicesPanel[i].SetupPanel(upgrades[i]);
        }

        yield return new WaitForSecondsRealtime(.5f);
        for (int i = 0; i < upgradeChoicesPanel.Length; i++)
        {
            upgradeChoicesPanel[i].canHover = true;
        }
    }

    public IEnumerator RerollRoutine(SO_UpgradeData[] upgrades)
    {
        for (int i = 0; i < upgradeChoicesPanel.Length; i++)
        {
            yield return new WaitForSecondsRealtime(.4f);
            upgradeChoicesPanel[i].SetupPanel(upgrades[i]);
        }

        yield return new WaitForSecondsRealtime(.5f);
        for (int i = 0; i < upgradeChoicesPanel.Length; i++)
        {
            upgradeChoicesPanel[i].canHover = true;
        }
    }

    public void Reroll(SO_UpgradeData[] upgrades)
    {
        StartCoroutine(RerollRoutine(upgrades));
    }

    public void SetupUpgrades(SO_UpgradeData[] upgrades,int upgradesTaken)
    {
        StartCoroutine(ScreenOpenRoutine(upgrades,upgradesTaken));

    }

    private IEnumerator UpgradeScreenExitRoutine()
    {
        MMF_ImageSprite imageSprite = brainFeedback.GetFeedbackOfType<MMF_ImageSprite>();
        int brainDegredationSpriteIndexClamp = Mathf.Clamp(brainSpriteIndex + 1, 0, 4);
        imageSprite.NewSprite = brainDegredationSprites[brainDegredationSpriteIndexClamp];

        brainFeedback.PlayFeedbacks();
        yield return new WaitForSecondsRealtime(.75f);

        screenCloseFeedback.PlayFeedbacks();
        yield return new WaitForSecondsRealtime(.25f);

        OpenMenu();
    }

    public void UpgradeSelected(SO_UpgradeData upgrade)
    {
        StartCoroutine(UpgradeScreenExitRoutine());

    }

    public void Reroll()
    {
        Events.UpgradeEvents.Reroll?.Invoke();
    }

}