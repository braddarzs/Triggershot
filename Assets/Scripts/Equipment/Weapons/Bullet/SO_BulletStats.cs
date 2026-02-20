using UnityEngine;

[CreateAssetMenu(fileName = "SO_BulletStats", menuName = "Scriptable Objects/SO_BulletStats")]
public class SO_BulletStats : ScriptableObject
{
    public GameObject bulletPrefab;

    public float critMultiplier;
    public float critChance;
    public int baseDamage;
    public bool useGravity;
    public float gravityScale;
    public float projectileSpeed = 5f;
    public float bulletLifetime = 5f;
    public LayerMask hitMask = ~0;

    public float explosionRange = 0f;
    public int explosionDamage;

    public int pierceMax = 0;
    public int splitMax = 0;
    public float splitAngle = 20f;

    public SO_BulletTracer bulletTracerConfig;
}
