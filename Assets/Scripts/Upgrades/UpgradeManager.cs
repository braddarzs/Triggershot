using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
public class UpgradeManager : MonoBehaviour
{
    [SerializeField] Transform briefcaseSpawnpoint;
    [SerializeField] GameObject playerUI;
    [SerializeField] GameObject briefcasePrefab;
    [SerializeField] GameObject upgradesPanelPrefab;
    [SerializeField] GameObject upgradePrefab;
    [SerializeField] GameObject healthPrefab;
    [SerializeField] SO_UpgradesData upgradesData;

    [SerializeField] Image blinkImage;
    [SerializeField] AudioClip breatheClip;

    private GameObject currentUpgradesPanel = null;

    private void OnEnable()
    {
        Events.UpgradeEvents.TriggerSuitcase += SpawnBriefcase;
        Events.UpgradeEvents.TriggerUpgrade += SpawnUpgrades;
        Events.UpgradeEvents.UpgradeChosen += UpgradeChosen;
    }

    private void OnDisable()
    {
        Events.UpgradeEvents.TriggerSuitcase -= SpawnBriefcase;
        Events.UpgradeEvents.TriggerUpgrade -= SpawnUpgrades;
        Events.UpgradeEvents.UpgradeChosen -= UpgradeChosen;
    }
    private void Start()
    {
        DOTween.defaultTimeScaleIndependent = true;
    }

    private void SpawnBriefcase()
    {
        GameObject briefcase = GameObject.FindGameObjectWithTag("Briefcase");
        if (briefcase != null) return;
        briefcase = Instantiate(briefcasePrefab);
        briefcase.transform.position = briefcaseSpawnpoint.position;
    }

    private void SpawnUpgrades()
    {
        GameObject upgradesPanel = Instantiate(upgradesPanelPrefab, playerUI.transform);
        currentUpgradesPanel = upgradesPanel;

        CanvasGroup cg = upgradesPanel.GetComponent<CanvasGroup>();
        if (cg == null) cg = upgradesPanel.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        upgradesPanel.transform.localScale = Vector3.one * 0.8f;

        Time.timeScale = 0f;

        SO_UpgradeData[] upgrades = GenerateUpgrades();

        Sequence seq = DOTween.Sequence().SetUpdate(true);

        seq.Append(cg.DOFade(1f, 0.3f));
        seq.Join(upgradesPanel.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack));

        for (int i = 0; i < upgrades.Length; i++)
        {
            SO_UpgradeData data = upgrades[i];

            GameObject upgradeItem = Instantiate(upgradePrefab, upgradesPanel.transform);
            upgradeItem.transform.localScale = Vector3.zero;

            UpgradePanel panelScript = upgradeItem.GetComponent<UpgradePanel>();
            panelScript.SetupPanel(data);

            seq.Append(upgradeItem.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack));
        }

        seq.Play();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Events.GameEvents.GamePaused?.Invoke();
        Events.SoundEvents.AdjustMusic?.Invoke(0.25f, 0.85f);
    }


    private SO_UpgradeData[] GenerateUpgrades()
    {
        SO_UpgradeData[] upgradeData = new SO_UpgradeData[3];
        int rarityTotalWeight = 0;

        foreach (RarityChance rarityChance in upgradesData.rarityChances)
            rarityTotalWeight += rarityChance.chance;

        HashSet<UpgradeGroup> usedGroups = new HashSet<UpgradeGroup>();

        for (int i = 0; i < 3; i++)
        {
            int roll = Random.Range(1, rarityTotalWeight);
            int cumulative = 0;
            Rarity rarityRolled = Rarity.Common;

            foreach (RarityChance rarityChance in upgradesData.rarityChances)
            {
                cumulative += rarityChance.chance;
                if (roll < cumulative)
                {
                    rarityRolled = rarityChance.rarity;
                    break;
                }
            }

            UpgradeTable table = null;
            foreach (UpgradeTable upgradeTable in upgradesData.upgradeTables)
            {
                if (upgradeTable.rarity == rarityRolled)
                {
                    table = upgradeTable;
                    break;
                }
            }

            List<int> availableIndexes = new List<int>();
            for (int j = 0; j < table.Upgrades.Length; j++)
                availableIndexes.Add(j);

            SO_UpgradeData chosenUpgrade = null;

            while (availableIndexes.Count > 0)
            {
                int randomIndex = Random.Range(0, availableIndexes.Count);
                int upgradeIndex = availableIndexes[randomIndex];
                availableIndexes.RemoveAt(randomIndex);

                SO_UpgradeData candidate = table.Upgrades[upgradeIndex];
                if (!usedGroups.Contains(candidate.upgradeGroup))
                {
                    chosenUpgrade = candidate;
                    usedGroups.Add(candidate.upgradeGroup);
                    break;
                }
            }

            if (chosenUpgrade != null)
                upgradeData[i] = chosenUpgrade;
        }

        return upgradeData;
    }


    private void UpgradeChosen(SO_UpgradeData upgrade)
    {

        upgrade.ApplyUpgrade();

        Destroy(currentUpgradesPanel);
        currentUpgradesPanel = null;

        blinkImage.gameObject.SetActive(true);
        Color imageColour = blinkImage.color;
        imageColour.a = 1f;
        blinkImage.color = imageColour;

        Sequence seq = DOTween.Sequence();
        seq.Append(blinkImage.DOFade(0f, 2f).SetEase(Ease.InOutQuad))
           .OnComplete(() => blinkImage.gameObject.SetActive(false));

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Events.GameEvents.GameResumed?.Invoke();
        Events.SoundEvents.AdjustMusic?.Invoke(0.25f, 1f);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Events.SoundEvents.PlaySound?.Invoke(breatheClip,player,player.transform.position,true,1f,1f,1f);

    }
}
