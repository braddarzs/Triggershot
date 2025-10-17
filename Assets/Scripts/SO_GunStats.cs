using UnityEngine;

[CreateAssetMenu(fileName = "SO_GunStats", menuName = "Scriptable Objects/SO_GunStats")]
public class SO_GunStats : ScriptableObject
{
    public int damage = 10;
    public float projectileSpeed = 5f;
    public int bulletsPerShot = 1;
    public Vector2 Spread = Vector2.zero;

    public int magazineSize = 30;
    public float reloadTime = 1f;
    public float shotCooldown = 0.2f;
    public bool automatic;

    public AudioClip reloadSound;
    public AudioClip shotSound;
    public AudioClip blankSound;

    public bool useGravity;
    public float gravityScale;

    public SO_BulletTracer bulletTracerConfig;
}
