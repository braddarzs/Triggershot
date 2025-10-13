using UnityEngine;

[CreateAssetMenu(fileName = "SO_RoomData", menuName = "Rooms/SO_RoomData")]
public class SO_RoomData : ScriptableObject
{
    [Header("Enemy Data")]
    public SO_EnemyData[] enemies;

    public int enemiesToSpawn;
    public float timeBetweenSpawns;
}
