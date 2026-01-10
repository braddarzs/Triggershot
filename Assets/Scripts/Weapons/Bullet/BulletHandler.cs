using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static ES3;

public class BulletHandler : MonoBehaviour
{
    [Header("FX")]
    public GameObject bloodParticles;
    public AudioClip missBulletSound;
    public AudioClip hitBulletSound;
    [SerializeField] GameObject explosionParticles;

    [Header("Stats")]
    public SO_BulletStats bulletStats;

    [HideInInspector]
    public GameObject bulletPrefab;
    [HideInInspector]
    public int baseDamage;
    [HideInInspector]
    public float explosionRange = 0f;
    [HideInInspector]
    public int explosionDamage;
    [HideInInspector]
    public int pierceMax;
    [HideInInspector]
    public int splitMax;
    [HideInInspector]
    public float splitAngle;
    [HideInInspector]
    public float projectileSpeed;
    [HideInInspector]
    public float bulletLifetime;
    [HideInInspector]
    public float bulletGravity;
    [HideInInspector]
    public bool useGravity;
    [HideInInspector]
    public LayerMask hitMask;

    [HideInInspector]
    public SO_BulletTracer bulletTracerConfig;

    public List<Action<Transform,Vector3, GameObject>> OnBulletSpawned = new List<Action<Transform, Vector3, GameObject>>();

    public List<Func<GameObject, GameObject, Vector3, Vector3, bool>> OnBulletCollision =
    new List<Func<GameObject, GameObject, Vector3, Vector3, bool>>();

    private void Awake()
    {
        bulletPrefab = bulletStats.bulletPrefab;
        baseDamage = bulletStats.baseDamage;
        explosionRange = bulletStats.explosionRange;
        explosionDamage = bulletStats.explosionDamage;
        pierceMax = bulletStats.pierceMax;
        splitMax = bulletStats.splitMax;
        splitAngle = bulletStats.splitAngle;
        bulletTracerConfig = bulletStats.bulletTracerConfig;
        projectileSpeed = bulletStats.projectileSpeed;
        bulletLifetime = bulletStats.bulletLifetime;
        bulletGravity = bulletStats.gravityScale;
        useGravity = bulletStats.useGravity;
        hitMask = bulletStats.hitMask;

        OnBulletCollision.Add(HandleCollisionExplosion);
        OnBulletCollision.Add(HandleCollisionPierce);
        OnBulletSpawned.Add(HandleSpawnedSplitShot);
    }


    public GameObject SetupBullet(Transform bulletOrigin,Vector3 shootDirection,bool callSpawnFunctions)
    {
        GameObject bullet = Instantiate(bulletPrefab,bulletOrigin.position, Quaternion.LookRotation(shootDirection));

        if (bulletTracerConfig != null)
        {
            bulletTracerConfig.SetupTrail(bullet.GetComponent<TrailRenderer>());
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
        Vector3 velocity = direction * projectileSpeed;
        Vector3 position = bullet.transform.position;

        float lifetime = bulletLifetime;

        while (lifetime > 0f)
        {
            float delta = Time.deltaTime;
            lifetime -= delta;

            if (useGravity)
                velocity += Vector3.down * bulletGravity * delta;

            Vector3 nextPos = position + velocity * delta;

            if (Physics.Raycast(position, (nextPos - position).normalized, out RaycastHit hit, Vector3.Distance(position, nextPos), hitMask, QueryTriggerInteraction.Ignore))
            {
                HandleCollision(bullet, hit.transform.gameObject, hit.point, hit.normal);
            }

            if (bullet == null) break;
            bullet.transform.position = nextPos;
            bullet.transform.forward = velocity.normalized;
            position = nextPos;

            yield return null;
        }

        Destroy(bullet);
    }

    private void HandleSpawnedSplitShot(Transform bulletOrigin, Vector3 shootDirection, GameObject bullet)
    {
        if (splitMax <= 0 || bullet.GetComponent<BulletCondition>().canSplit == false) return; 
        StartCoroutine(SplitShotRoutine(bulletOrigin, shootDirection,bullet));
    }

    private IEnumerator SplitShotRoutine(Transform bulletOrigin, Vector3 shootDirection, GameObject bullet)
    {
        yield return new WaitForSeconds(0.05f);

        if (bullet == null)
            yield break;

        float angleStep = (splitMax > 1) ? splitAngle / (splitMax - 1) : 0f;
        float startAngle = -splitAngle * 0.5f;

        Vector3 baseDir = shootDirection.normalized;

        for (int i = 0; i < splitMax; i++)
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
            ParticleManager.SpawnParticles(bloodParticles, objectCollided, hitPoint, Quaternion.LookRotation(-normal), false, 3f);
            objectHealth.ChangeHealth(-baseDamage, hitPoint);
        }

        bool destroyBullet = true;

        foreach (var handler in OnBulletCollision)
        {
            destroyBullet = handler.Invoke(bullet, objectCollided, hitPoint, normal);
            
        }

        if(destroyBullet)
        {
            Destroy(bullet);
        }


    }

    private bool HandleCollisionExplosion(GameObject bullet, GameObject objectCollided, Vector3 hitPoint, Vector3 normal)
    {
        if (explosionRange <= 0f) return true;

        Collider[] objectsHit = Physics.OverlapSphere(hitPoint, explosionRange, hitMask);

        ParticleManager.SpawnParticles(explosionParticles, objectCollided, hitPoint, Quaternion.LookRotation(Vector3.zero), false, 1f);

        foreach (Collider collider in objectsHit)
        {
            HealthComponent health = collider.gameObject.GetComponent<HealthComponent>();
            if (health)
            {

                Events.SoundEvents.PlaySound?.Invoke(hitBulletSound, objectCollided, hitPoint, true, 1f, 0.8f, 1f);
                health.ChangeHealth(-explosionDamage,hitPoint);
            }
        }

        return true;
    }

    private bool HandleCollisionPierce(GameObject bullet, GameObject objectCollided, Vector3 hitPoint, Vector3 normal)
    {
        if (pierceMax <= 0) return true;

        BulletCondition bulletCondition = bullet.GetComponent<BulletCondition>();
        HealthComponent objectHealth = objectCollided.GetComponent<HealthComponent>();

        if (pierceMax <= bulletCondition.targetsPierced || objectHealth == null)
        {
            return true;
        }
        return false;
    }

}
