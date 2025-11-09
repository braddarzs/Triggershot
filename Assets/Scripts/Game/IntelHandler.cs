using UnityEngine;

public class IntelHandler : MonoBehaviour
{
    public int intel { get; private set; }
    [SerializeField] int upgradeIntelRequirement;

    private void OnEnable()
    {
        Events.PlayerEvents.IncrementIntel += IncrementIntel;
    }

    private void OnDisable()
    {
        Events.PlayerEvents.IncrementIntel -= IncrementIntel;
    }

    private void IncrementIntel(int incrementValue)
    {
        print("here");
        intel += incrementValue;
        CheckIntel();
    }

    private void CheckIntel()
    {
        if(intel >= upgradeIntelRequirement)
        {
            Events.UpgradeEvents.TriggerUpgrade?.Invoke("Random");
            intel -= upgradeIntelRequirement;
        }
    }
}
