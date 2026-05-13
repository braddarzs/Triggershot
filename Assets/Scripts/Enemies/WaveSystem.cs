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
    public int Wave = 0;
    private GameObject player;
    [SerializeField] int minimumSpawnDistance;
    private bool enemiesAlive = false;
    private bool firstWave = true;
    Coroutine currentWaveRoutine;
    public float difficultyHealthScaling = 1f;
    [SerializeField] Transform enemySpawnsParent;
    [SerializeField] Transform bossSpawnsParent;
    [SerializeField] List<Transform> enemySpawns;
    [SerializeField] List<Transform> bossSpawns;

    private bool briefcaseSpawned = false;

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
        foreach(Transform spawn in enemySpawnsParent)
        {
            enemySpawns.Add(spawn);
        }
        foreach (Transform spawn in bossSpawnsParent)
        {
            bossSpawns.Add(spawn);
        }
        player = GameObject.FindGameObjectWithTag("Player");
        NextWaveSetup();
    }

    private void StartNextWave(SO_UpgradeData upgradeData)
    {
        if (!briefcaseSpawned) return;
        briefcaseSpawned = false;
        List<GameObject> enemiesToSpawn = GenerateEnemies();
        currentWaveRoutine = StartCoroutine(WaveHandler(enemiesToSpawn));
    }

    private void CheckForEnemies(Vector3 position)
    {
        print("enemy death");
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        print(enemies.Length);
        if(enemies.Length == 0)
        {
            NextWaveSetup();
        }
    }

    private void NextWaveSetup()
    {
        enemiesAlive = true;
        Wave++;
        UpdateHighestWave();
        briefcaseSpawned = true;
        Events.WaveEvents.WaveEnded?.Invoke(Wave);
    }

    private void UpdateHighestWave()
    {
        if(Wave > ES3.Load<int>("Endless_HighestWave",0))
        {
            ES3.Save<int>("Endless_HighestWave",Wave);
        }
    }

    private IEnumerator WaveHandler(List<GameObject> enemiesToSpawn)
    {
        float waveStrength = firstWave ? 1f : Mathf.Pow(wavesData.waveStrengthScaling, Wave);
        firstWave = false;

        yield return new WaitForSeconds(2f);
        HandleWaveEvents();

        foreach (GameObject enemyPrefab in enemiesToSpawn)
        {
            SpawnEnemy(enemyPrefab, waveStrength,enemySpawns);
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }

    private void HandleWaveEvents()
    {
        if (Wave % 3 == 0)
        {
            Events.UpgradeEvents.SpawnGadget?.Invoke();
        }

        if (Wave % 5 == 0)
        {
            StartCoroutine(SpawnBossRoutine());
        }

        if(Wave == 5)
        {
            GetComponent<IntelUnlock>().UnlockIntel();
        }
    }

    private IEnumerator SpawnBossRoutine()
    {
        float waveStrength = Mathf.Pow(wavesData.waveStrengthScaling, Wave);
        int amountToSpawn = Wave / 5;
        for(int i= 0; i < amountToSpawn; i++)
        {
            GameObject boss = SpawnEnemy(wavesData.bossPrefab, waveStrength,bossSpawns);
            yield return new WaitForSeconds(3.5f);
        }

    }

    private GameObject SpawnEnemy(GameObject prefab, float waveStrength, List<Transform> spawns)
    {
        Transform spawnPoint = GetValidSpawnPoint(spawns);
        if (spawnPoint == null)
        {
            Debug.LogWarning("No valid spawn point found!");
            return null;
        }

        Vector3 spawnPos = GetNavMeshPosition(spawnPoint.position);

        GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);

        ApplyScaling(enemy, waveStrength);

        return enemy;
    }

    private Transform GetValidSpawnPoint(List<Transform> spawns)
    {
        List<int> availableIndexes = new List<int>();
        for (int i = 0; i < spawns.Count; i++)
            availableIndexes.Add(i);

        while (availableIndexes.Count > 0)
        {
            int randomIndex = Random.Range(0, availableIndexes.Count);
            Transform point = spawns[randomIndex].transform;

            float distance = Vector3.Distance(player.transform.position, point.position);
            if (distance > minimumSpawnDistance)
                return point;

            availableIndexes.RemoveAt(randomIndex);
        }

        return null;
    }

    private Vector3 GetNavMeshPosition(Vector3 position)
    {
        NavMeshHit hit;
        if (NavMesh.SamplePosition(position, out hit, 2f, NavMesh.AllAreas))
            return hit.position;

        return position;
    }
    private void ApplyScaling(GameObject enemy, float waveStrength)
    {
        HealthComponent health = enemy.GetComponent<HealthComponent>();
        if (health == null) return;

        int extraHealth = Mathf.RoundToInt((health.MaxHealth * waveStrength) - health.MaxHealth);

        health.ChangeMaxHealth(extraHealth);
        health.ChangeHealth(extraHealth);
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
