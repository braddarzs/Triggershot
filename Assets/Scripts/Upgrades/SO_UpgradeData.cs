using UnityEngine;

[CreateAssetMenu(fileName = "SO_UpgradeData", menuName = "Upgrades/SO_UpgradeData")]
public abstract class SO_UpgradeData : ScriptableObject
{
    public string upgradeName;
    public string upgradeDescription;
    public Color upgradeColour;
    public Sprite upgradeImage;

    public abstract void ApplyUpgrade();
}
