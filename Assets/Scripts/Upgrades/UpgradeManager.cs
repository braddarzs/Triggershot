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
    [SerializeField] SO_UpgradesData[] allWeaponUpgradesData;
    [SerializeField] SO_UpgradesData currentWeaponUpgradesData;
    [SerializeField] SO_UpgradesData currentPlayerUpgradesData;
    [SerializeField] SO_UpgradesData currentUpgradesData;
    [SerializeField] Image blinkImage;
    [SerializeField] AudioClip breatheClip;

    private GameObject currentUpgradesPanel = null;
    public List<SO_UpgradeData> currentUpgrades = new List<SO_UpgradeData>();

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

        int selectedWeaponID = ES3.Load<int>("WeaponID", 1);

        if (currentWeaponUpgradesData != null) return;

        foreach(SO_UpgradesData upgradesData in allWeaponUpgradesData)
        {
            if(upgradesData.weaponID == selectedWeaponID)
            {
                currentWeaponUpgradesData = upgradesData;
                break;
            }
        }
    }

    private void SpawnBriefcase()
    {
        if (GameObject.FindGameObjectWithTag("Briefcase") != null) return;
        GameObject briefcase = Instantiate(briefcasePrefab);
        briefcase.transform.position = briefcaseSpawnpoint.position;
    }

    private void SpawnUpgrades(string type)
    {
        if (type == "Random")
        {
            int randomIndex = Random.Range(1, 3);
            if (randomIndex == 1)
            {
                currentUpgradesData = currentPlayerUpgradesData;
            }
            else currentUpgradesData = currentWeaponUpgradesData;
        }
        else if (type == "Player") currentUpgradesData = currentPlayerUpgradesData;
        else currentUpgradesData = currentWeaponUpgradesData;

        currentUpgradesPanel = Instantiate(upgradesPanelPrefab, playerUI.transform);
        SetupUpgradePanel(currentUpgradesPanel);
        Time.timeScale = 0f;
        SO_UpgradeData[] upgrades = GenerateUpgrades();
        AnimateUpgradePanel(currentUpgradesPanel, upgrades);
        ShowCursorAndPause();
    }

    private void SetupUpgradePanel(GameObject upgradesPanel)
    {
        CanvasGroup cg = upgradesPanel.GetComponent<CanvasGroup>();
        if (cg == null) cg = upgradesPanel.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        upgradesPanel.transform.localScale = Vector3.one * 0.8f;
    }

    private void AnimateUpgradePanel(GameObject upgradesPanel, SO_UpgradeData[] upgrades)
    {
        CanvasGroup cg = upgradesPanel.GetComponent<CanvasGroup>();
        Sequence seq = DOTween.Sequence().SetUpdate(true);
        seq.Append(cg.DOFade(1f, 0.3f));
        seq.Join(upgradesPanel.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack));

        foreach (SO_UpgradeData data in upgrades)
        {
            if (data == null) continue;
            GameObject upgradeItem = Instantiate(upgradePrefab, upgradesPanel.transform);
            upgradeItem.transform.localScale = Vector3.zero;
            upgradeItem.GetComponent<UpgradePanel>().SetupPanel(data);
            seq.Append(upgradeItem.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack));
        }
        seq.Play();
    }

    private void ShowCursorAndPause()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Events.GameEvents.GamePaused?.Invoke();
        Events.SoundEvents.AdjustMusic?.Invoke(0.25f, 0.85f);
    }

    private SO_UpgradeData[] GenerateUpgrades()
    {
        SO_UpgradeData[] upgradeData = new SO_UpgradeData[3];
        int rarityTotalWeight = CalculateRarityWeight();
        HashSet<UpgradeGroup> usedGroups = new HashSet<UpgradeGroup>();

        for (int i = 0; i < 3; i++)
        {
            Rarity rarityRolled = RollRarity(rarityTotalWeight);
            UpgradeTable table = GetUpgradeTable(rarityRolled);
            SO_UpgradeData chosenUpgrade = ChooseUniqueUpgrade(table, usedGroups);
            if (chosenUpgrade != null) upgradeData[i] = chosenUpgrade;
        }
        return upgradeData;
    }

    private int CalculateRarityWeight()
    {
        int total = 0;
        foreach (RarityChance rarityChance in currentUpgradesData.rarityChances)
            total += rarityChance.chance;
        return total;
    }

    private Rarity RollRarity(int rarityTotalWeight)
    {
        int roll = Random.Range(1, rarityTotalWeight);
        int cumulative = 0;
        foreach (RarityChance rarityChance in currentUpgradesData.rarityChances)
        {
            cumulative += rarityChance.chance;
            if (roll < cumulative) return rarityChance.rarity;
        }
        return Rarity.Common;
    }

    private UpgradeTable GetUpgradeTable(Rarity rarityRolled)
    {
        foreach (UpgradeTable upgradeTable in currentUpgradesData.upgradeTables)
            if (upgradeTable.rarity == rarityRolled) return upgradeTable;
        return null;
    }

    private SO_UpgradeData ChooseUniqueUpgrade(UpgradeTable table, HashSet<UpgradeGroup> usedGroups)
    {
        List<int> availableIndexes = new List<int>();
        for (int i = 0; i < table.Upgrades.Length; i++) availableIndexes.Add(i);

        while (availableIndexes.Count > 0)
        {
            int randomIndex = Random.Range(0, availableIndexes.Count);
            int upgradeIndex = availableIndexes[randomIndex];
            availableIndexes.RemoveAt(randomIndex);
            SO_UpgradeData candidate = table.Upgrades[upgradeIndex];

            if(!candidate.repeatable)
            {
                bool alreadyOwned = false;
                foreach (SO_UpgradeData upgrade in currentUpgrades)
                {
                    if (upgrade == candidate)
                    {
                        alreadyOwned = true;
                        break;
                    }
                } if (alreadyOwned) continue;
            }

            if (!usedGroups.Contains(candidate.upgradeGroup))
            {
                usedGroups.Add(candidate.upgradeGroup);
                return candidate;
            }
        }
        return null;
    }

    private void UpgradeChosen(SO_UpgradeData upgrade)
    {
        currentUpgrades.Add(upgrade);
        upgrade.ApplyUpgrade();
        CloseUpgradesPanel();
        PlayUpgradeBlink();
        ResumeGame();
        PlayBreatheSound();
    }

    private void CloseUpgradesPanel()
    {
        Destroy(currentUpgradesPanel);
        currentUpgradesPanel = null;
    }

    private void PlayUpgradeBlink()
    {
        blinkImage.gameObject.SetActive(true);
        Color imageColour = blinkImage.color;
        imageColour.a = 1f;
        blinkImage.color = imageColour;
        Sequence seq = DOTween.Sequence();
        seq.Append(blinkImage.DOFade(0f, 2f).SetEase(Ease.InOutQuad))
           .OnComplete(() => blinkImage.gameObject.SetActive(false));
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Events.GameEvents.GameResumed?.Invoke();
        Events.SoundEvents.AdjustMusic?.Invoke(0.25f, 1f);
    }

    private void PlayBreatheSound()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Events.SoundEvents.PlaySound?.Invoke(breatheClip, player, player.transform.position, true, 1f, 1f, 1f);
    }
}
