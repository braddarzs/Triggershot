using UnityEngine;

[System.Serializable]
public class RarityChance
{
    public Rarity rarity;
    public int chance;
}

[System.Serializable]
public class UpgradeTable
{
    public Rarity rarity;
    public SO_UpgradeData[] Upgrades;
}

[CreateAssetMenu(fileName = "SO_UpgradesData", menuName = "Scriptable Objects/SO_UpgradesData")]
public class SO_UpgradesData : ScriptableObject
{
    public int weaponID;

    public RarityChance[] rarityChances;

    public UpgradeTable[] upgradeTables;
}
