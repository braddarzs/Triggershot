using UnityEngine;

public class EnemyDrops : MonoBehaviour
{
    [SerializeField] GameObject healthPackPrefab;
    [SerializeField] float healthPackChance;
    [SerializeField] GameObject suppliesPrefab;
    [SerializeField] float suppliesChance;


    public void SpawnDrop()
    {
        float roll = Random.Range(0f, 1f);
        if (roll <= suppliesChance)
        {
            GameObject supplies = Instantiate(suppliesPrefab);
            supplies.transform.position = gameObject.transform.position;
            return;
        }

        if (roll <= healthPackChance)
        {
            GameObject healthPack = Instantiate(healthPackPrefab);
            healthPack.transform.position = gameObject.transform.position;
        }
    }
}
