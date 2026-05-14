using MoreMountains.Feedbacks;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.AppUI.Core;
using UnityEngine;
using UnityEngine.UIElements;
using static ES3;
using static UnityEngine.UI.Image;
using Random = UnityEngine.Random;

public class BulletHandler : MonoBehaviour
{
    [Header("FX")]
    public GameObject bloodParticlesPrefab;
    public AudioClip missBulletSound;
    public AudioClip hitBulletSound;
    [SerializeField] GameObject explosionParticles;

    [Header("Stats")]
    [SerializeField] WeaponHandler WeaponHandler;

    public GameObject bulletPrefab;
    [SerializeField] SO_WeaponEventsChannel weaponEventsChannel;
    [SerializeField] MMF_Player damageNumbersFeedback;
    [SerializeField] MMF_Player onHitFeedback;
    private BulletPool bulletPool;
    private BloodPool bloodPool;

    public List<Action<Transform,Vector3, GameObject>> OnBulletSpawned = new List<Action<Transform, Vector3, GameObject>>();

    public List<Func<GameObject, GameObject, Vector3, Vector3, bool>> OnBulletCollision = new List<Func<GameObject, GameObject, Vector3, Vector3, bool>>();

    private void Awake()
    {
        OnBulletCollision.Add(HandleCollisionExplosion);
        OnBulletCollision.Add(HandleCollisionPierce);
        OnBulletSpawned.Add(HandleSpawnedSplitShot);
        bulletPool = GetComponent<BulletPool>();
        bloodPool = GetComponent<BloodPool>();
    }


    public GameObject SetupBullet(Transform bulletOrigin,Vector3 shootDirection,bool callSpawnFunctions)
    {

        GameObject bullet = bulletPool.Get();
        bullet.transform.SetPositionAndRotation(bulletOrigin.position,bulletOrigin.rotation);

        var trail = bullet.GetComponent<TrailRenderer>();
        if (trail != null)
        {
            trail.Clear();
        }

        if (WeaponHandler.bulletTracerConfig != null)
        {
            WeaponHandler.bulletTracerConfig.SetupTrail(bullet.GetComponent<TrailRenderer>());
        }
        else bullet.GetComponent<TrailRenderer>().enabled = false;

        if(callSpawnFunctions)
        {
            CallSpawnFunctions(bulletOrigin, shootDirection, bullet);
        }

        return bullet;
    }

    private void CallSpawnFunctions(Transform bulletOrigin, Vector3 shootDirection,GameObject bullet)
    {
        foreach (var callback in OnBulletSpawned)
        {
            callback?.Invoke(bulletOrigin, shootDirection, bullet);
        }
    }

    public IEnumerator SimulateBullet(GameObject bullet, Vector3 direction)
    {
        Vector3 velocity = direction * WeaponHandler.FinalProjectileSpeed;
        Vector3 position = bullet.transform.position;

        float lifetime = WeaponHandler.FinalBulletLifetime;

        while (lifetime > 0f && bullet.activeInHierarchy)
        {
            float delta = Time.deltaTime;
            lifetime -= delta;

            if (WeaponHandler.baseWeaponStats.useGravity)
                velocity += Vector3.down * WeaponHandler.FinalGravityScale * delta;

            Vector3 nextPos = position + velocity * delta;

            if (Physics.Raycast(position, (nextPos - position).normalized, out RaycastHit hit, Vector3.Distance(position, nextPos), WeaponHandler.baseWeaponStats.hitMask, QueryTriggerInteraction.Ignore))
            {
                HandleCollision(bullet, hit.transform.gameObject, hit.point, hit.normal);
            }

            if (bullet == null) break;
            bullet.transform.position = nextPos;
            bullet.transform.forward = velocity.normalized;
            position = nextPos;

            yield return null;
        }

        if (!bullet.activeInHierarchy)
            yield break;

        bulletPool.Release(bullet);
    }

    private void HandleSpawnedSplitShot(Transform bulletOrigin, Vector3 shootDirection, GameObject bullet)
    {
        if (WeaponHandler.FinalSplitMax <= 0 || bullet.GetComponent<BulletCondition>().canSplit == false) return; 
        StartCoroutine(SplitShotRoutine(bulletOrigin, shootDirection,bullet));
    }

    private IEnumerator SplitShotRoutine(Transform bulletOrigin, Vector3 shootDirection, GameObject bullet)
    {
        yield return new WaitForSeconds(0.05f);

        if (bullet == null)
            yield break;

        float angleStep = (WeaponHandler.FinalSplitMax > 1) ? WeaponHandler.FinalSplitAngle / (WeaponHandler.FinalSplitMax - 1) : 0f;
        float startAngle = -WeaponHandler.FinalSplitAngle * 0.5f;

        Vector3 baseDir = shootDirection.normalized;

        for (int i = 0; i < WeaponHandler.FinalSplitMax; i++)
        {
            float angle = startAngle + angleStep * i;

            Quaternion rot = Quaternion.AngleAxis(angle, Vector3.up);
            Vector3 spreadDir = (rot * baseDir).normalized;

            GameObject newBullet = SetupBullet(bullet.transform, spreadDir,false);
            newBullet.GetComponent<BulletCondition>().canSplit = false;
            CallSpawnFunctions(bulletOrigin, spreadDir, newBullet);

            StartCoroutine(SimulateBullet(newBullet, spreadDir));
        }
    }


    public void HandleCollision(GameObject bullet, GameObject objectCollided, Vector3 hitPoint, Vector3 normal)
    {
        BulletCondition bulletCondition = bullet.GetComponent<BulletCondition>();

        if (bulletCondition.targetsHit.Contains(objectCollided)) return;
        bulletCondition.targetsHit.Add(objectCollided);

        HealthComponent objectHealth = objectCollided.GetComponent<HealthComponent>();
        if (objectHealth != null)
        {

            GameObject bloodParticles = Instantiate(bloodParticlesPrefab,hitPoint, Quaternion.LookRotation(-normal));
            bloodParticles.GetComponent<BloodParticleCollision>().bloodPool = bloodPool;

            int finalDamage = Convert.ToInt32(WeaponHandler.FinalDamage);
            bool isCrit = Random.value <= WeaponHandler.FinalCritChance;

            if (isCrit)
            {
                finalDamage = Mathf.FloorToInt(finalDamage * WeaponHandler.FinalCritMultiplier);
            }

            weaponEventsChannel?.OnBulletHit?.Invoke(isCrit);

            damageNumbersFeedback?.PlayFeedbacks(hitPoint, finalDamage);
            objectHealth.ChangeHealth(-finalDamage, hitPoint);
        }
        else onHitFeedback?.PlayFeedbacks(hitPoint);

        bool destroyBullet = true;

        foreach (var handler in OnBulletCollision)
        {
            destroyBullet = handler.Invoke(bullet, objectCollided, hitPoint, normal);
            
        }

        if(destroyBullet)
        {
            bulletPool.Release(bullet);
        }


    }

    private bool HandleCollisionExplosion(GameObject bullet, GameObject objectCollided, Vector3 hitPoint, Vector3 normal)
    {
        if (WeaponHandler.FinalExplosionRange <= 0f) return true;

        Collider[] objectsHit = Physics.OverlapSphere(hitPoint, WeaponHandler.FinalExplosionRange, WeaponHandler.baseWeaponStats.hitMask);
        float scale = WeaponHandler.FinalExplosionRange;
        ParticleManager.SpawnParticles(explosionParticles, objectCollided, hitPoint, Quaternion.LookRotation(Vector3.zero), scale, false, 4f);

        foreach (Collider collider in objectsHit)
        {
            HealthComponent health = collider.gameObject.GetComponent<HealthComponent>();
            if (health)
            {
                weaponEventsChannel?.OnBulletHit?.Invoke(false);
                damageNumbersFeedback?.PlayFeedbacks(hitPoint, WeaponHandler.FinalExplosionDamage);

                Events.SoundEvents.PlaySound?.Invoke(hitBulletSound, objectCollided, hitPoint, true, 1f, 0.8f, 1f);
                health.ChangeHealth(-Convert.ToInt32(WeaponHandler.FinalExplosionDamage), hitPoint);
            }
        }

        return true;
    }

    private bool HandleCollisionPierce(GameObject bullet, GameObject objectCollided, Vector3 hitPoint, Vector3 normal)
    {
        if (WeaponHandler.FinalSplitMax <= 0) return true;

        BulletCondition bulletCondition = bullet.GetComponent<BulletCondition>();
        HealthComponent objectHealth = objectCollided.GetComponent<HealthComponent>();

        if (WeaponHandler.FinalPierceMax <= bulletCondition.targetsPierced || objectHealth == null)
        {
            return true;
        }
        return false;
    }

}
