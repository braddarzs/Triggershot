using UnityEngine;

public class LevelEscapeTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        Events.GameEvents.ExitEnabled?.Invoke();
    }
}
