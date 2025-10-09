using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "SO_UpgradeData", menuName = "Upgrades/SO_UpgradeData")]
public abstract class SO_UpgradeData : ScriptableObject
{
    public string upgradeName;
    public string upgradeDescription;
    public Sprite upgradeImage;
    public Rarity upgradeRarity;
    public UpgradeGroup upgradeGroup;

    public VolumeProfile visuals;
    public int priority;

    public abstract void ApplyUpgrade();
}
