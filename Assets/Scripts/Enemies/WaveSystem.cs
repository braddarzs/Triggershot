using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WaveSystem : MonoBehaviour
{
    public SO_Wave wavesData;
    [SerializeField] float timeBetweenSpawns = 0.5f;
    private GameObject[] spawnPoints;
    private int wave = 0;
    private bool enemiesAlive = false;

    private void OnEnable()
    {
        Events.EnemyEvents.EnemyDeath += CheckForEnemies;
    }

    private void OnDisable()
    {
        Events.EnemyEvents.EnemyDeath -= CheckForEnemies;
    }

    private void Start()
    {
        spawnPoints = GameObject.FindGameObjectsWithTag("SpawnPoint");
        StartCoroutine(NextWave());
    }

    private void CheckForEnemies()
    {
        print("enemy death");
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        print(enemies.Length);
        if(enemies.Length == 1)
        {
            print(enemies[0].name);
            enemiesAlive = false;
        }
    }

    private IEnumerator NextWave()
    {
        Events.WaveEvents.WaveEnded?.Invoke(wave + 1);
        yield return new WaitForSeconds(wavesData.timeBetweenWaves);
        enemiesAlive = true;
        wave++;
        List<GameObject> enemiesToSpawn = GenerateEnemies();
        StartCoroutine(Wave(enemiesToSpawn));
    }

    private IEnumerator Wave(List<GameObject> enemiesToSpawn)
    {
        foreach(GameObject enemyPrefab in enemiesToSpawn)
        {
            Transform randomSpawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)].transform;
            GameObject enemy = Instantiate(enemyPrefab);
            enemy.transform.position = randomSpawnPoint.position;
            yield return new WaitForSeconds(timeBetweenSpawns);
        }

        while(enemiesAlive)
        {
            yield return new WaitForSeconds(0.1f);
        }
        StartCoroutine(NextWave());
    }

    private List<GameObject> GenerateEnemies()
    {
        int waveSize = Mathf.RoundToInt(wavesData.initialSize * Mathf.Pow(wavesData.waveSizeScaling, wave));
        int waveWeight = Mathf.RoundToInt(wavesData.initialWeight * Mathf.Pow(wavesData.waveWeightScaling, wave));
        List<GameObject> enemiesToSpawn = new List<GameObject>();

        foreach (SO_EnemyData enemyData in wavesData.enemies)
        {
            if (waveSize <= 0) break;
            while(waveWeight >= enemyData.weight)
            {
                waveWeight -= enemyData.weight;
                waveSize--;
                enemiesToSpawn.Add(enemyData.prefab);
            }
        }
        print(enemiesToSpawn.Count);
        return enemiesToSpawn;
    }
    
}
