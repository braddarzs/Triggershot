using System.Collections;
using UnityEngine;

public class HealthPackSpawner : MonoBehaviour
{
    [SerializeField] GameObject healthPackPrefab;
    [SerializeField] float spawnRate;

    private GameObject currentHealthPack = null;

    private void Start()
    {
        StartCoroutine(HealthPackRoutine());
    }

    private IEnumerator HealthPackRoutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(spawnRate);
            if (currentHealthPack == null)
            {
                currentHealthPack = Instantiate(healthPackPrefab,transform.position,Quaternion.identity);
            }
        }
    }

}
