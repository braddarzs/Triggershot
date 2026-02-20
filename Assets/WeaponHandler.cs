using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponHandler : MonoBehaviour
{
    [Header("Bullet Stats")]
    public float FinalCritMultiplier
    {
        get
        {
            float value = baseWeaponStats.critMultiplier;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.critMultiplier);

            return value;
        }
    }
    public float FinalCritChance
    {
        get
        {
            float value = baseWeaponStats.critChance;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.critChance);

            return value;
        }
    }
    public float FinalDamage
    {
        get
        {
            float value = baseWeaponStats.baseDamage;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.baseDamage);

            return value;
        }
    }
    public float FinalGravityScale
    {
        get
        {
            float value = baseWeaponStats.bulletGravity;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.bulletGravity);

            return value;
        }
    }
    public float FinalProjectileSpeed
    {
        get
        {
            float value = baseWeaponStats.projectileSpeed;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.projectileSpeed);

            return value;
        }
    }
    public float FinalBulletLifetime
    {
        get
        {
            float value = baseWeaponStats.bulletLifetime;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.bulletLifetime);

            return value;
        }
    }

    public SO_BulletTracer bulletTracerConfig;

    [Header("Weapon Stats")]
    public float FinalBulletsPerShot
    {
        get
        {
            float value = baseWeaponStats.bulletsPerShot;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.bulletsPerShot);

            return value;
        }
    }
    public Vector2 FinalSpread
    {
        get
        {
            Vector2 value = baseWeaponStats.spread;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.spread);

            return value;
        }
    }
    public Vector2 FinalScopedSpread
    {
        get
        {
            Vector2 value = baseWeaponStats.scopedSpread;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.scopedSpread);

            return value;
        }
    }
    public Vector2 FinalRecoil
    {
        get
        {
            Vector2 value = baseWeaponStats.recoil;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.recoil);

            return value;
        }
    }
    public Vector2 FinalScopedRecoil
    {
        get
        {
            Vector2 value = baseWeaponStats.scopedRecoil;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.scopedRecoil);

            return value;
        }
    }
    public float FinalMagazineSize
    {
        get
        {
            float value = baseWeaponStats.magazineSize;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.magazineSize);

            return value;
        }
    }
    public float FinalReloadTime
    {
        get
        {
            float value = baseWeaponStats.reloadTime;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.reloadTime);

            return value;
        }
    }
    public float FinalShotCooldown
    {
        get
        {
            float value = baseWeaponStats.shotCooldown;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.shotCooldown);

            return value;
        }
    }

    [Header("Upgrade Stats")]
    public float FinalExplosionRange
    {
        get
        {
            float value = baseWeaponStats.explosionRange;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.explosionRange);

            return value;
        }
    }
    public float FinalExplosionDamage
    {
        get
        {
            float value = baseWeaponStats.explosionDamage;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.explosionDamage);

            return value;
        }
    }
    public float FinalPierceMax
    {
        get
        {
            float value = baseWeaponStats.pierceMax;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.pierceMax);

            return value;
        }
    }
    public float FinalSplitMax
    {
        get
        {
            float value = baseWeaponStats.splitMax;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.splitMax);

            return value;
        }
    }
    public float FinalSplitAngle
    {
        get
        {
            float value = baseWeaponStats.splitAngle;

            foreach (var buff in activeBuffs)
                if (buff is SO_WeaponBuff weaponBuff)
                    value = statsHandler.ApplyModifier(value, weaponBuff.splitAngle);

            return value;
        }
    }

    public bool automatic;

    public SO_WeaponStats baseWeaponStats;

    public List<SO_Buff> activeBuffs = new List<SO_Buff>();

    public StatsHandler statsHandler;

    private void Start()
    {
        statsHandler = GetComponent<StatsHandler>();
    }

}
