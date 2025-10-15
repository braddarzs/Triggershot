using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Room : MonoBehaviour
{
    [SerializeField] GameObject spawnPointsParent;
    private List<GameObject> spawnPoints;
    [SerializeField] GameObject[] doors;
    public SO_RoomData roomData;
    private List<GameObject> enemiesAlive;
    private GameObject player;
    private bool roomTriggered = false;

    private void Start()
    {
        spawnPoints = new List<GameObject>();
        player = GameObject.FindGameObjectWithTag("Player");
        enemiesAlive = new List<GameObject>();
        foreach (Transform child in spawnPointsParent.transform)
        {
            spawnPoints.Add(child.gameObject);
        }
    }

    public virtual void TriggerRoom()
    {
        if (roomTriggered) return;
        roomTriggered = true;
        LockRoom(true);
        StartCoroutine(SpawnEnemies());
    }

    public virtual void LockRoom(bool state)
    {
        foreach (GameObject door in doors)
        {
            door.SetActive(state);
        }
    }

    public virtual IEnumerator SpawnEnemies()
    {
        List<GameObject> enemies = GenerateEnemies();

        foreach (GameObject enemyPrefab in enemies)
        {
            Transform spawnFound = null;

            List<int> availableIndexes = new List<int>();
            for (int j = 0; j < spawnPoints.Count; j++)
                availableIndexes.Add(j);

            while (availableIndexes.Count > 0)
            {
                int randomIndex = Random.Range(0, availableIndexes.Count);
                Transform randomSpawnPoint = spawnPoints[randomIndex].transform;
                float distance = Vector3.Distance(player.transform.position, randomSpawnPoint.position);
                if (distance > 4f)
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
            enemiesAlive.Add(enemy);
            HealthComponent enemyHealth = enemy.GetComponent<HealthComponent>();

            yield return new WaitForSeconds(roomData.timeBetweenSpawns);
        }

        while (enemiesAlive.Count > 0)
        {
            enemiesAlive.RemoveAll(enemy => enemy == null);
            yield return new WaitForSeconds(0.2f);
        }

        LockRoom(false);
        Events.UpgradeEvents.TriggerUpgrade?.Invoke();
    }

    private List<GameObject> GenerateEnemies()
    {
        List<GameObject> enemiesGenerated = new List<GameObject>();

        float totalChance = 0f;
        foreach (var enemy in roomData.enemies)
            totalChance += enemy.spawnChance;

        print(totalChance);
        for (int i = 0; i < roomData.enemiesToSpawn; i++)
        {
            float roll = Random.Range(0f, totalChance);
            float cumulative = 0f;

            foreach (var enemy in roomData.enemies)
            {
                cumulative += enemy.spawnChance;
                if (roll <= cumulative)
                {
                    enemiesGenerated.Add(enemy.prefab);
                    break;
                }
            }
        }

        return enemiesGenerated;
    }
}
