using System.Collections;
using UnityEngine;
using static UnityEngine.Android.AndroidGame;

public class EnemyGun : MonoBehaviour
{
    public SO_GunStats gunStats;

    public int shotsInMagazine = 0;
    [HideInInspector]
    public int damage;
    [HideInInspector]
    public float projectileSpeed;
    [HideInInspector]
    public int bulletsPerShot;
    [HideInInspector]
    public Vector2 spread;
    [HideInInspector]
    public int magazineSize;
    [HideInInspector]
    public float reloadTime;
    [HideInInspector]
    public float shotCooldown;
    [HideInInspector]
    public bool useGravity = false;
    [HideInInspector]
    public float bulletGravity = 9.81f;

    [Header("Bullet Simulation Settings")]
    [SerializeField] private float bulletLifetime = 5f;
    [SerializeField] private LayerMask hitMask = ~0;
    [SerializeField] GameObject bulletOrigin;
    private void Awake()
    {
        damage = gunStats.damage;
        projectileSpeed = gunStats.projectileSpeed;
        bulletsPerShot = gunStats.bulletsPerShot;
        spread = gunStats.Spread;
        magazineSize = gunStats.magazineSize;
        reloadTime = gunStats.reloadTime;
        shotCooldown = gunStats.shotCooldown;
        useGravity = gunStats.useGravity;
        bulletGravity = gunStats.gravityScale;
        shotsInMagazine = magazineSize;
    }

    [SerializeField] GameObject bulletPrefab;

    public void Shoot(Transform playerTransform)
    {
        for(int i=0; i<bulletsPerShot; i++)
        {
            Vector3 direction = (playerTransform.position - gameObject.transform.position).normalized;

            direction = ApplySpread(direction);

            GameObject bullet = Instantiate(bulletPrefab, bulletOrigin.transform.position, Quaternion.identity);

            if (gunStats.bulletTracerConfig != null)
            {
                gunStats.bulletTracerConfig.SetupTrail(bullet.GetComponent<TrailRenderer>());
            }
            else bullet.GetComponent<TrailRenderer>().enabled = false;

            StartCoroutine(SimulateBullet(bullet, direction));
        }
    }

    private IEnumerator SimulateBullet(GameObject bullet, Vector3 direction)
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
                HandleBulletImpact(hit);
                Destroy(bullet);
                yield break;
            }

            bullet.transform.position = nextPos;
            bullet.transform.forward = velocity.normalized;
            position = nextPos;

            yield return null;
        }

        Destroy(bullet);
    }

    private Vector3 ApplySpread(Vector3 direction)
    {
        if (spread == Vector2.zero) return direction;

        float spreadX = Random.Range(-spread.x, spread.x);
        float spreadY = Random.Range(-spread.y, spread.y);
        Quaternion spreadRotation = Quaternion.Euler(spreadY, spreadX, 0);
        return spreadRotation * direction;
    }

    private void HandleBulletImpact(RaycastHit hit)
    {
        Vector3 hitPoint = hit.point;
        HealthComponent health = hit.transform.GetComponent<HealthComponent>();

        if (health)
        {
            health.ChangeHealth(-damage);
        }
    }
}
