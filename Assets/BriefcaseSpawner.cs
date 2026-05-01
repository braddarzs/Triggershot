using UnityEngine;

public class BriefcaseSpawner : MonoBehaviour
{
    [SerializeField] GameObject briefcasePrefab;

    private GameObject currentBriefcase;


    private void OnEnable()
    {
        Events.WaveEvents.WaveEnded += SpawnSuitcase;
    }

    private void OnDisable()
    {
        Events.WaveEvents.WaveEnded -= SpawnSuitcase;
    }

    private void SpawnSuitcase(int wave)
    {
        if (currentBriefcase != null) return;
        currentBriefcase = Instantiate(briefcasePrefab, transform.position , Quaternion.identity);                                                                                                                                                                        

        Briefcase briefcase = currentBriefcase.GetComponent<Briefcase>();
        briefcase.UpgradeType = CalculateUpgradeType(wave);
    }

    private string CalculateUpgradeType(int wave)
    {
        if (wave % 5 == 0) return "Player";
        return "Weapon";
    }
}
