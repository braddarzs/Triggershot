using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.Rendering.DebugUI;

public class WaveSystem : MonoBehaviour
{
    public SO_Wave wavesData;
    [SerializeField] float timeBetweenSpawns = 0.5f;
    private GameObject[] spawnPoints;
    public int Wave = 0;
    private GameObject player;
    [SerializeField] int minimumSpawnDistance;
    private bool enemiesAlive = false;
    private bool firstWave = true;
    Coroutine currentWaveRoutine;
    public float difficultyHealthScaling = 1f;

    private void OnEnable()
    {
        Events.EnemyEvents.EnemyDeath += CheckForEnemies;
        Events.UpgradeEvents.UpgradeChosen += StartNextWave;
    }

    private void OnDisable()
    {
        Events.UpgradeEvents.UpgradeChosen -= StartNextWave;
        Events.EnemyEvents.EnemyDeath -= CheckForEnemies;
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        spawnPoints = GameObject.FindGameObjectsWithTag("SpawnPoint");
        NextWaveSetup();
    }

    private void StartNextWave(SO_UpgradeData upgradeData)
    {
        if (currentWaveRoutine != null) return;
        List<GameObject> enemiesToSpawn = GenerateEnemies();
        currentWaveRoutine = StartCoroutine(WaveHandler(enemiesToSpawn));
    }

    private void CheckForEnemies(Vector3 position)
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

    private void NextWaveSetup()
    {
        enemiesAlive = true;
        Wave++;
        Events.WaveEvents.WaveEnded?.Invoke(Wave);
    }

    private IEnumerator WaveHandler(List<GameObject> enemiesToSpawn)
    {
        float waveStrength = 1f;
        if(!firstWave) waveStrength = Mathf.Pow(wavesData.waveStrengthScaling, Wave);
        firstWave = false;

        if (Wave % 3 == 0)
        {
            Events.UpgradeEvents.SpawnGadget?.Invoke();
        }

        foreach (GameObject enemyPrefab in enemiesToSpawn)
        {
            Transform spawnFound = null;

            List<int> availableIndexes = new List<int>();
            for (int j = 0; j < spawnPoints.Length; j++)
                availableIndexes.Add(j);

            while (availableIndexes.Count > 0)
            {
                int randomIndex = Random.Range(0, availableIndexes.Count);
                Transform randomSpawnPoint = spawnPoints[randomIndex].transform;
                float distance = Vector3.Distance(player.transform.position, randomSpawnPoint.position);
                if (distance > minimumSpawnDistance)
                {
                    spawnFound = randomSpawnPoint;
                    break;
                }
                availableIndexes.RemoveAt(randomIndex);
            }

            Vector3 spawnPos = spawnFound.position;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(spawnPos, out hit, 2.0f, NavMesh.AllAreas))
            {
                spawnPos = hit.position;
            }

            GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

            HealthComponent enemyHealth = enemy.GetComponent<HealthComponent>();
            if(enemyHealth != null)
            {
                enemyHealth.ChangeMaxHealth(Mathf.RoundToInt((enemyHealth.MaxHealth * waveStrength) - enemyHealth.MaxHealth));
                enemyHealth.ChangeHealth(Mathf.RoundToInt((enemyHealth.Health * waveStrength) - enemyHealth.Health));

            }
            yield return new WaitForSeconds(timeBetweenSpawns);
        }

        while(enemiesAlive)
        {
            yield return new WaitForSeconds(0.1f);
        }

        currentWaveRoutine = null;

        NextWaveSetup();
    }

    private List<GameObject> GenerateEnemies()
    {
        int waveSize = wavesData.initialSize;
        if(!firstWave) waveSize = Mathf.RoundToInt(wavesData.initialSize * Mathf.Pow(wavesData.waveSizeScaling, Wave));
        List<GameObject> enemiesToSpawn = new List<GameObject>();

        List<SO_EnemyData> availableEnemies = new List<SO_EnemyData>();
        foreach (SO_EnemyData enemyData in wavesData.enemies)
        {
            if (enemyData.waveUnlocked <= Wave)
                availableEnemies.Add(enemyData);
        }

        float totalChance = 0f;
        foreach (var enemy in availableEnemies)
            totalChance += enemy.spawnChance;

        print(totalChance);
        for (int i = 0; i < waveSize; i++)
        {
            float roll = Random.Range(0f, totalChance);
            float cumulative = 0f;

            foreach (var enemy in availableEnemies)
            {
                cumulative += enemy.spawnChance;
                if (roll <= cumulative)
                {
                    enemiesToSpawn.Add(enemy.prefab);
                    break;
                }
            }
        }

        return enemiesToSpawn;
    }
    
}
