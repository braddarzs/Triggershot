using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] Transform briefcaseSpawnpoint;
    [SerializeField] GameObject playerUI;
    [SerializeField] GameObject briefcasePrefab;
    [SerializeField] GameObject upgradesPanelPrefab;
    [SerializeField] GameObject upgradePrefab;
    [SerializeField] GameObject healthPrefab;
    [SerializeField] SO_UpgradesData upgradesData;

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
        int childCount = upgradesPanel.transform.childCount;
        Transform[] upgradePositions = new Transform[childCount];

        for (int i = 0; i < childCount; i++)
        {
            upgradePositions[i] = upgradesPanel.transform.GetChild(i);
        }

        SO_UpgradeData[] upgrades = GenerateUpgrades();

        for (int y = 0; y < upgradePositions.Length; y++)
        {
            GameObject upgradeItem = Instantiate(upgradePrefab);

            upgradeItem.transform.SetParent(upgradesPanel.transform, false);

            upgradeItem.transform.position = upgradePositions[y].position;

            UpgradePanel upgradePanelScript = upgradeItem.GetComponent<UpgradePanel>();
            upgradePanelScript.SetupPanel(upgrades[y]);
        }

        Time.timeScale = 0f;
        AudioListener.pause = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Events.GameEvents.GamePaused?.Invoke();
    }


    private SO_UpgradeData[] GenerateUpgrades()
    {
        SO_UpgradeData[] upgradeData = new SO_UpgradeData[3];
        int rarityTotalWeight = 0;

        foreach(RarityChance rarityChance in upgradesData.rarityChances)
        {
            rarityTotalWeight += rarityChance.chance;
        }

        for (int i = 0; i < 3; i++)
        {
            int roll = Random.Range(1, rarityTotalWeight);
            int cumulitive = 0;
            Rarity rarityRolled = Rarity.Common;
            foreach (RarityChance rarityChance in upgradesData.rarityChances)
            {
                cumulitive += rarityChance.chance;
                if(roll < cumulitive)
                {
                    rarityRolled = rarityChance.rarity;
                    break;
                }
            }
            UpgradeTable table = null;
            foreach (UpgradeTable upgradeTable in upgradesData.upgradeTables)
            {
                if(upgradeTable.rarity == rarityRolled)
                {
                    table = upgradeTable; break;
                }
            }
            SO_UpgradeData upgrade = table.Upgrades[Random.Range(0, table.Upgrades.Length - 1)];
            upgradeData[i] = upgrade;
        }
        return upgradeData;
    }

    private void UpgradeChosen(SO_UpgradeData upgrade)
    {

        upgrade.ApplyUpgrade();

        Destroy(currentUpgradesPanel);
        currentUpgradesPanel = null;

        Time.timeScale = 1f;
        AudioListener.pause = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Events.GameEvents.GameResumed?.Invoke();

    }
}
