using UnityEngine;

[CreateAssetMenu(fileName = "SO_WeaponStats", menuName = "Scriptable Objects/SO_WeaponStats")]
public class SO_WeaponStats : SO_Stats,IStats 
{

    [Header("Bullet stats")]
    public float critMultiplier;
    public float critChance;
    public int baseDamage;
    public float projectileSpeed;
    public float bulletLifetime;
    public float bulletGravity;
    public bool useGravity;
    public LayerMask hitMask;

    [Header("Gun stats")]
    public int bulletsPerShot;
    public Vector2 spread;
    public Vector2 scopedSpread;
    public Vector2 recoil;
    public Vector2 scopedRecoil;
    public int magazineSize;
    public float reloadTime;
    public float shotCooldown;

    [Header("Upgrade stats")]

    public float explosionRange;
    public int explosionDamage;

    public int pierceMax;
    public int splitMax;
    public float splitAngle;
}