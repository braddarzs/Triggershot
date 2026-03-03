using UnityEngine;

public class BriefcaseSpawner : MonoBehaviour
{
    [SerializeField] GameObject briefcase;

    private GameObject currentBriefcase;


    private void OnEnable()
    {
        Events.UpgradeEvents.TriggerSuitcase += SpawnSuitcase;
    }

    private void OnDisable()
    {
        Events.UpgradeEvents.TriggerSuitcase -= SpawnSuitcase;
    }

    private void SpawnSuitcase()
    {
        if (currentBriefcase != null) return;
        currentBriefcase = Instantiate(briefcase , transform.position , Quaternion.identity);
    }
}
