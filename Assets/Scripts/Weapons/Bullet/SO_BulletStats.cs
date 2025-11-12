using UnityEngine;

[CreateAssetMenu(fileName = "SO_BulletStats", menuName = "Scriptable Objects/SO_BulletStats")]
public class SO_BulletStats : ScriptableObject
{
    public GameObject bulletPrefab;

    public int baseDamage;

    public float explosionRange = 0f;
    public int explosionDamage;

    public int pierceMax;

    public SO_BulletTracer bulletTracerConfig;
}
