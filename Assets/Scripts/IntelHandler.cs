using UnityEngine;

public class IntelHandler : MonoBehaviour
{
    public int intel { get; private set; }

    private void OnEnable()
    {
        Events.PlayerEvents.IncrementIntel += (int incrementValue) => intel += incrementValue;
    }

    private void OnDisable()
    {
        Events.PlayerEvents.IncrementIntel -= (int incrementValue) => intel += incrementValue;
    }
}
