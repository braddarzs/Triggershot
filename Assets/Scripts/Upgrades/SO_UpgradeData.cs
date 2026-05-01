using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_UpgradeData", menuName = "Upgrades/SO_UpgradeData")]
public abstract class SO_UpgradeData : ScriptableObject
{
    public bool isGadget;
    public AbilityType abilityType;

    public string upgradeName;
    public string upgradeDescription;
    public Sprite upgradeImage;
    public Rarity upgradeRarity;
    public List<UpgradeType> upgradeTypesToDisable;
    public UpgradeGroup upgradeGroup;
    public UpgradeType upgradeType;
    public bool repeatable;

    public abstract void ApplyUpgrade();
}
