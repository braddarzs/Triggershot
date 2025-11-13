using UnityEngine;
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
    public SO_BulletTracer bulletTracerConfig;

    [Header("Misc")]
    public LayerMask bulletMask;

    private void Awake()
    {
        bulletPrefab = bulletStats.bulletPrefab;
        baseDamage = bulletStats.baseDamage;
        explosionRange = bulletStats.explosionRange;
        explosionDamage = bulletStats.explosionDamage;
        pierceMax = bulletStats.pierceMax;
        bulletTracerConfig = bulletStats.bulletTracerConfig;
    }


    public GameObject SetupBullet(Transform bulletOrigin,Vector3 shootDirection)
    {
        GameObject bullet = Instantiate(bulletPrefab,bulletOrigin.position, Quaternion.LookRotation(shootDirection));

        if (bulletTracerConfig != null)
        {
            bulletTracerConfig.SetupTrail(bullet.GetComponent<TrailRenderer>());
        }
        else bullet.GetComponent<TrailRenderer>().enabled = false;

        return bullet;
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
            objectHealth.ChangeHealth(-baseDamage);
        }

        if (explosionRange > 0f) HandleExplosion(objectCollided,hitPoint);

        if(pierceMax <= bulletCondition.targetsPierced || objectHealth == null)
        {
            Destroy(bullet);
        }
    }

    private void HandleExplosion(GameObject objectCollided,Vector3 hitPoint)
    {
        Collider[] objectsHit = Physics.OverlapSphere(hitPoint, explosionRange, bulletMask);

        ParticleManager.SpawnParticles(explosionParticles, objectCollided, hitPoint, Quaternion.LookRotation(Vector3.zero), false, 1f);

        foreach (Collider collider in objectsHit)
        {
            HealthComponent health = collider.gameObject.GetComponent<HealthComponent>();
            if (health)
            {

                Events.SoundEvents.PlaySound?.Invoke(hitBulletSound, objectCollided, hitPoint, true, 1f, 0.8f, 1f);
                health.ChangeHealth(-explosionDamage);
            }
        }
    }


}
