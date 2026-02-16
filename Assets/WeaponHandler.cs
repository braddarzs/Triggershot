using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponHandler : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float FinalCritMultiplier
    {
        get
        {
            float value = baseWeaponStats.critMultiplier;

            foreach (var buff in activeBuffs)
            {
                if (buff.critMultiplier == 0) continue;

                if (buff.isMultiplicative)
                    value *= buff.critMultiplier;
                else
                    value += buff.critMultiplier;
            }

            return value;
        }
    }
    public float FinalCritChance
    {
        get
        {
            float value = baseWeaponStats.critChance;

            foreach (var buff in activeBuffs)
            {
                if (buff.critChance == 0) continue;

                if (buff.isMultiplicative)
                    value *= buff.critChance;
                else
                    value += buff.critChance;
            }

            return value;
        }
    }
    public int FinalDamage
    {
        get
        {
            int value = baseWeaponStats.baseDamage;

            foreach (var buff in activeBuffs)
            {
                if (buff.baseDamage == 0) continue;

                if (buff.isMultiplicative)
                    value = Mathf.RoundToInt(value * buff.baseDamage);
                else
                    value += buff.baseDamage;
            }

            return value;
        }
    }
    public float FinalGravityScale
    {
        get
        {
            float value = baseWeaponStats.bulletGravity;

            foreach (var buff in activeBuffs)
            {
                if (buff.bulletGravity == 0) continue;

                if (buff.isMultiplicative)
                    value *= buff.bulletGravity;
                else
                    value += buff.bulletGravity;
            }

            return value;
        }
    }
    public float FinalProjectileSpeed
    {
        get
        {
            float value = baseWeaponStats.projectileSpeed;

            foreach (var buff in activeBuffs)
            {
                if (buff.projectileSpeed == 0) continue;

                if (buff.isMultiplicative)
                    value *= buff.projectileSpeed;
                else
                    value += buff.projectileSpeed;
            }

            return value;
        }
    }
    public float FinalBulletLifetime
    {
        get
        {
            float value = baseWeaponStats.bulletLifetime;

            foreach (var buff in activeBuffs)
            {
                if (buff.bulletLifetime == 0) continue;

                if (buff.isMultiplicative)
                    value *= buff.bulletLifetime;
                else
                    value += buff.bulletLifetime;
            }

            return value;
        }
    }

    public float explosionRange = 0f;
    public int explosionDamage;

    public int pierceMax = 0;
    public int splitMax = 0;
    public float splitAngle = 20f;

    public SO_BulletTracer bulletTracerConfig;

    [Header("Weapon Settings")]

    [Header("Gun Stats")]
    public int FinalBulletsPerShot
    {
        get
        {
            int value = baseWeaponStats.bulletsPerShot;

            foreach (var buff in activeBuffs)
            {
                if (buff.bulletsPerShot == 0) continue;

                if (buff.isMultiplicative)
                    value = Mathf.RoundToInt(value * buff.bulletsPerShot);
                else
                    value += buff.bulletsPerShot;
            }

            return value;
        }
    }
    public Vector2 FinalSpread
    {
        get
        {
            Vector2 value = baseWeaponStats.spread;

            foreach (var buff in activeBuffs)
            {
                if (buff.spread == Vector2.zero) continue;

                if (buff.isMultiplicative)
                    value *= buff.spread;
                else
                    value += buff.spread;
            }

            return value;
        }
    }
    public Vector2 FinalScopedSpread
    {
        get
        {
            Vector2 value = baseWeaponStats.scopedSpread;

            foreach (var buff in activeBuffs)
            {
                if (buff.scopedSpread == Vector2.zero) continue;

                if (buff.isMultiplicative)
                    value *= buff.scopedSpread;
                else
                    value += buff.scopedSpread;
            }

            return value;
        }
    }
    public Vector2 FinalRecoil
    {
        get
        {
            Vector2 value = baseWeaponStats.recoil;

            foreach (var buff in activeBuffs)
            {
                if (buff.recoil == Vector2.zero) continue;

                if (buff.isMultiplicative)
                    value *= buff.recoil;
                else
                    value += buff.recoil;
            }

            return value;
        }
    }
    public Vector2 FinalScopedRecoil
    {
        get
        {
            Vector2 value = baseWeaponStats.scopedRecoil;

            foreach (var buff in activeBuffs)
            {
                if (buff.scopedRecoil == Vector2.zero) continue;

                if (buff.isMultiplicative)
                    value *= buff.scopedRecoil;
                else
                    value += buff.scopedRecoil;
            }

            return value;
        }
    }
    public int FinalMagazineSize
    {
        get
        {
            int value = baseWeaponStats.magazineSize;

            foreach (var buff in activeBuffs)
            {
                if (buff.magazineSize == 0) continue;

                if (buff.isMultiplicative)
                    value = Mathf.RoundToInt(value * buff.magazineSize);
                else
                    value += buff.magazineSize;
            }

            return value;
        }
    }
    public float FinalReloadTime
    {
        get
        {
            float value = baseWeaponStats.reloadTime;

            foreach (var buff in activeBuffs)
            {
                if (buff.reloadTime == 0) continue;

                if (buff.isMultiplicative)
                    value *= buff.reloadTime;
                else
                    value += buff.reloadTime;
            }

            return value;
        }
    }
    public float FinalShotCooldown
    {
        get
        {
            float value = baseWeaponStats.shotCooldown;

            foreach (var buff in activeBuffs)
            {
                if (buff.shotCooldown == 0) continue;

                if (buff.isMultiplicative)
                    value *= buff.shotCooldown;
                else
                    value += buff.shotCooldown;
            }

            return value;
        }
    }

    public bool automatic;

    public SO_WeaponBuff baseWeaponStats;

    public List<SO_WeaponBuff> activeBuffs = new List<SO_WeaponBuff>();

    public void ApplyBuff(SO_WeaponBuff weaponBuff)
    {
        activeBuffs.Add(weaponBuff);

        if(weaponBuff.temporaryDuration > 0)
        {
            StartCoroutine(RemoveBuffAfterDuration(weaponBuff,weaponBuff.temporaryDuration));
        }
    }

    public void RemoveBuff(SO_WeaponBuff weaponBuff)
    {
        activeBuffs.Remove(weaponBuff);
    }

    private IEnumerator RemoveBuffAfterDuration(SO_WeaponBuff weaponBuff,float duration)
    {
        yield return new WaitForSeconds(duration);
        activeBuffs.Remove(weaponBuff);
    } 

}
