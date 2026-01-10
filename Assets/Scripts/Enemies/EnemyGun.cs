using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Android.AndroidGame;

public class EnemyGun : MonoBehaviour
{
    public SO_GunStats gunStats;

    public int shotsInMagazine = 0;
    [HideInInspector]
    public int damage;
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

    [Header("Bullet Simulation Settings")]
    [SerializeField] GameObject bulletOrigin;
    [SerializeField] BulletHandler bulletHandler;
    private void Awake()
    {
        damage = gunStats.damage;
        bulletsPerShot = gunStats.bulletsPerShot;
        spread = gunStats.Spread;
        magazineSize = gunStats.magazineSize;
        reloadTime = gunStats.reloadTime;
        shotCooldown = gunStats.shotCooldown;
        shotsInMagazine = magazineSize;
    }

    [SerializeField] GameObject bulletPrefab;

    public void Shoot(Transform playerTransform)
    {
        for(int i=0; i<bulletsPerShot; i++)
        {
            Vector3 direction = (playerTransform.position - bulletOrigin.transform.position).normalized;

            direction = ApplySpread(direction);

            GameObject bullet = bulletHandler.SetupBullet(bulletOrigin.transform, direction, true);

            StartCoroutine(bulletHandler.SimulateBullet(bullet, direction));
        }
    }

    private Vector3 ApplySpread(Vector3 direction)
    {
        if (spread == Vector2.zero) return direction;

        float spreadX = Random.Range(-spread.x, spread.x);
        float spreadY = Random.Range(-spread.y, spread.y);
        Quaternion spreadRotation = Quaternion.Euler(spreadY, spreadX, 0);
        return spreadRotation * direction;
    }

}
