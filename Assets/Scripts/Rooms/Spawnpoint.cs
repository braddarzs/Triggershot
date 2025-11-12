using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawnpoint : MonoBehaviour
{
    [SerializeField] private SO_SpawnpointData spawnpointData;
    private List<GameObject> aliveEnemies = new List<GameObject>();

    public bool allEnemiesDefeated { get; private set; } = false;
    private bool isSpawning = false;

    public void ActivateSpawnpoint()
    {
        if (!isSpawning)
        {
            allEnemiesDefeated = false;
            StartCoroutine(SpawnEnemiesRoutine());
        }
    }

    private IEnumerator SpawnEnemiesRoutine()
    {
        isSpawning = true;

        yield return new WaitForSeconds(spawnpointData.timeBeforeFirstSpawn);

        foreach (SO_EnemyData enemyData in spawnpointData.enemies)
        {
            SpawnEnemy(enemyData);
            yield return new WaitForSeconds(spawnpointData.timeBetweenSpawns);
        }

        isSpawning = false;
    }

    private void SpawnEnemy(SO_EnemyData enemyData)
    {
        GameObject enemy = Instantiate(enemyData.prefab, transform.position, transform.rotation);
        aliveEnemies.Add(enemy);
    }

    private void Update()
    {
        if(allEnemiesDefeated == false)
        {
            aliveEnemies.RemoveAll(e => e == null);
            if ((aliveEnemies.Count <= 0) && (!isSpawning)) allEnemiesDefeated = true;
        }
    }
}