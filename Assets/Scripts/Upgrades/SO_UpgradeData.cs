using UnityEngine;

[CreateAssetMenu(fileName = "SO_UpgradeData", menuName = "Scriptable Objects/SO_UpgradeData")]
public class SO_UpgradeData : ScriptableObject
{
    public string upgradeName;
    public Color upgradeColour;
    public Upgrade upgrade;

}
