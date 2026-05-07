using DG.Tweening;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] GameObject briefcasePrefab;
    [SerializeField] SO_UpgradesData[] allWeaponUpgradesData;
    [SerializeField] SO_UpgradesData currentWeaponUpgradesData;
    [SerializeField] SO_UpgradesData currentPlayerUpgradesData;
    [SerializeField] SO_UpgradesData currentNewGadgetData;
    [SerializeField] SO_UpgradesData currentGadgetUpgradesData;
    [SerializeField] SO_UpgradesData currentUpgradesData;
    [SerializeField] MMF_Player upgradeFeedback;
    [SerializeField] Abilities playerAbilities;

    public UpgradeScreen upgradeScreen;
    public List<SO_UpgradeData> currentUpgrades = new List<SO_UpgradeData>();
    private HashSet<UpgradeType> disabledTypes = new HashSet<UpgradeType>();
    public int rerollsPerUpgrade;
    private int currentRerolls;

    private void OnEnable()
    {
        Events.UpgradeEvents.TriggerUpgrade += SpawnUpgrades;
        Events.UpgradeEvents.Reroll += Reroll;
        Events.UpgradeEvents.UpgradeChosen += UpgradeChosen;
    }

    private void OnDisable()
    {
        Events.UpgradeEvents.TriggerUpgrade -= SpawnUpgrades;
        Events.UpgradeEvents.UpgradeChosen -= UpgradeChosen;
    }

    private void Start()
    {
        currentRerolls = rerollsPerUpgrade;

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

    private void Reroll()
    {
        if (currentRerolls <= 0)
        {
            print(upgradeScreen.rerollButton);
            upgradeScreen.rerollButton.SetActive(false);
            return;
        }
        SO_UpgradeData[] upgrades;
        if (currentUpgradesData == currentGadgetUpgradesData || currentUpgradesData == currentNewGadgetData)
        {
            upgrades = GenerateGadgetUpgrades();
        } else upgrades = GenerateUpgrades();

        upgradeScreen.Reroll(upgrades);
        currentRerolls--;
        if (currentRerolls <= 0)
        {
            upgradeScreen.rerollButton.SetActive(false);
        }
    }

    private void SpawnUpgrades(string type)
    {
        AudioSource musicSource = GameObject.FindGameObjectWithTag("MusicManager").GetComponent<AudioSource>();
        musicSource.pitch -= .1f;

        if (rerollsPerUpgrade <= 0)
        {
            upgradeScreen.rerollButton.SetActive(false);
        }
        else upgradeScreen.rerollButton.SetActive(true);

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

        else if(type == "Gadget")
        {
            SO_UpgradeData[] gadgetUpgrades = GenerateGadgetUpgrades();

            upgradeScreen.SetupUpgrades(gadgetUpgrades, currentUpgrades.Count);
            return;
        }

        else currentUpgradesData = currentWeaponUpgradesData;

        SO_UpgradeData[] upgrades = GenerateUpgrades();

        upgradeScreen.SetupUpgrades(upgrades,currentUpgrades.Count);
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
    private SO_UpgradeData[] GenerateGadgetUpgrades()
    {
        SO_UpgradeData[] upgradeData = new SO_UpgradeData[3];
        HashSet<UpgradeGroup> usedGroups = new HashSet<UpgradeGroup>();

        int index = 0;

        bool abilitySlotAvailable = false;
        foreach (var ability in playerAbilities.abilities)
        {
            if (ability == null)
            {
                abilitySlotAvailable = true;
                break;
            }
        }

        if (abilitySlotAvailable)
        {
            currentUpgradesData = currentNewGadgetData;

            int rarityTotalWeight = CalculateRarityWeight();
            Rarity rarityRolled = RollRarity(rarityTotalWeight);
            UpgradeTable table = GetGadgetUpgradeTable(rarityRolled, currentNewGadgetData);

            SO_UpgradeData chosenUpgrade = ChooseUniqueGadget(table, usedGroups);

            if (chosenUpgrade != null)
            {
                upgradeData[index] = chosenUpgrade;
                index++;
            }
        }

        currentUpgradesData = currentGadgetUpgradesData;

        while (index < upgradeData.Length)
        {
            int rarityTotalWeight = CalculateRarityWeight();
            Rarity rarityRolled = RollRarity(rarityTotalWeight);
            UpgradeTable table = GetGadgetUpgradeTable(rarityRolled, currentGadgetUpgradesData);

            SO_UpgradeData chosenUpgrade = ChooseUniqueGadget(table, usedGroups);

            if (chosenUpgrade == null)
                break;

            upgradeData[index] = chosenUpgrade;
            index++;
        }

        return upgradeData;
    }

    private int CalculateRarityWeight()
    {
        int total = 0;
        Debug.Log(currentUpgradesData);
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
    private UpgradeTable GetGadgetUpgradeTable(Rarity rarityRolled,SO_UpgradesData gadgetUpgrades)
    {
        foreach (UpgradeTable upgradeTable in gadgetUpgrades.upgradeTables)
            if (upgradeTable.rarity == rarityRolled) return upgradeTable;
        return null;
    }

    private SO_UpgradeData ChooseUniqueUpgrade(
    UpgradeTable table,
    HashSet<UpgradeGroup> usedGroups)
    {
        List<int> availableIndexes = new List<int>();
        for (int i = 0; i < table.Upgrades.Length; i++)
            availableIndexes.Add(i);

        while (availableIndexes.Count > 0)
        {
            int randomIndex = Random.Range(0, availableIndexes.Count);
            int upgradeIndex = availableIndexes[randomIndex];
            availableIndexes.RemoveAt(randomIndex);

            SO_UpgradeData candidate = table.Upgrades[upgradeIndex];

            if (disabledTypes.Contains(candidate.upgradeType))
                continue;

            if (!candidate.repeatable && currentUpgrades.Contains(candidate))
                continue;

            if (usedGroups.Contains(candidate.upgradeGroup))
                continue;

            usedGroups.Add(candidate.upgradeGroup);
            return candidate;
        }

        return null;
    }

    private SO_UpgradeData ChooseUniqueGadget(UpgradeTable table, HashSet<UpgradeGroup> usedGroups)
    {
        List<int> availableIndexes = new List<int>();
        for (int i = 0; i < table.Upgrades.Length; i++)
            availableIndexes.Add(i);

        while (availableIndexes.Count > 0)
        {
            int randomIndex = Random.Range(0, availableIndexes.Count);
            int upgradeIndex = availableIndexes[randomIndex];

            SO_UpgradeData candidate = table.Upgrades[upgradeIndex];
            availableIndexes.RemoveAt(randomIndex);

            if (!candidate.repeatable && currentUpgrades.Contains(candidate))
                continue;

            if (candidate.isGadget)
            {
                bool gadgetMatched = false;
                Debug.Log("Checking candidate: " + candidate.name + " | Type: " + candidate.abilityType);

                foreach (MonoBehaviour ability in playerAbilities.abilities)
                {
                    if (ability is Gadget gadgetScript)
                    {
                        Debug.Log("Comparing with: " + gadgetScript.abilityType);

                        if (gadgetScript.abilityType.Equals(candidate.abilityType))
                        {
                            gadgetMatched = true;
                            Debug.Log("MATCH FOUND");
                        }
                    }
                }
                if (gadgetMatched) continue;
            }

            if (!candidate.isGadget)
            {
                bool gadgetMatched = false;

                Debug.Log("Checking candidate: " + candidate.name + " | Type: " + candidate.abilityType);

                foreach (MonoBehaviour ability in playerAbilities.abilities)
                {
                    if (ability is Gadget gadgetScript)
                    {
                        Debug.Log("Comparing with: " + gadgetScript.abilityType);

                        if (gadgetScript.abilityType.Equals(candidate.abilityType))
                        {
                            Debug.Log("MATCH FOUND");
                            gadgetMatched = true;
                            break;
                        }
                    }
                }

                if (!gadgetMatched)
                {
                    Debug.Log("NO MATCH  SKIPPING");
                    continue;
                }
            }

            if (usedGroups.Contains(candidate.upgradeGroup))
                continue;
            usedGroups.Add(candidate.upgradeGroup);

            return candidate;
        }

        return null;
    }

    private void UpgradeChosen(SO_UpgradeData upgrade)
    {
        currentUpgrades.Add(upgrade);
        upgrade.ApplyUpgrade();

        if (upgrade.upgradeTypesToDisable != null)
        {
            foreach (var type in upgrade.upgradeTypesToDisable)
                disabledTypes.Add(type);
        }

        currentRerolls = rerollsPerUpgrade;
        upgradeFeedback.PlayFeedbacks();
        AudioSource musicSource = GameObject.FindGameObjectWithTag("MusicManager").GetComponent<AudioSource>();
        musicSource.pitch += .1f;
    }

}
