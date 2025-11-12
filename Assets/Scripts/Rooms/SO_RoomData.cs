using UnityEngine;

[CreateAssetMenu(fileName = "SO_SpawnpointData", menuName = "Rooms/SO_SpawnpointData")]
public class SO_SpawnpointData : ScriptableObject
{
    [Header("Enemy Data")]
    public SO_EnemyData[] enemies;

    public float timeBeforeFirstSpawn;
    public float timeBetweenSpawns;
}
