using System.Collections.Generic;
using UnityEditor.Rendering.Universal;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "SO_UpgradeData", menuName = "Upgrades/SO_UpgradeData")]
public abstract class SO_UpgradeData : ScriptableObject
{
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
