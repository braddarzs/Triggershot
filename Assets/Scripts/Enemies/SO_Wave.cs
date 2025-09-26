using UnityEngine;

[CreateAssetMenu(fileName = "SO_Wave", menuName = "Scriptable Objects/Wave")]
public class SO_Wave : ScriptableObject
{
    [Header("General Wave Data")]
    public float timeBetweenWaves = 3f;

    [Header("Wave Size Data")]
    public int initialSize = 10;
    public int initialWeight = 10;
    public int maxAtOnce = 20;

    [Header("Wave Scaling Data")]
    public float waveSizeScaling = 1.5f;
    public float waveWeightScaling = 1.5f;
    public float waveStrengthScaling = 1.5f;

    [Header("Enemy Data")]
    public SO_EnemyData[] enemies;
}
