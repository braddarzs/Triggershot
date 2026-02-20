using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyGun : MonoBehaviour
{
    public SO_GunStats gunStats;

    public int shotsInMagazine = 0;

    [Header("Bullet Simulation Settings")]
    [SerializeField] GameObject bulletOrigin;
    [SerializeField] BulletHandler bulletHandler;

    [SerializeField] GameObject bulletPrefab;
    [SerializeField] WeaponHandler weaponHandler;

    public void Shoot(Transform playerTransform)
    {
        for(int i=0; i<weaponHandler.FinalBulletsPerShot; i++)
        {
            Vector3 direction = (playerTransform.position - bulletOrigin.transform.position).normalized;

            direction = ApplySpread(direction);

            GameObject bullet = bulletHandler.SetupBullet(bulletOrigin.transform, direction, true);

            StartCoroutine(bulletHandler.SimulateBullet(bullet, direction));
        }
    }

    private Vector3 ApplySpread(Vector3 direction)
    {
        if (weaponHandler.FinalSpread == Vector2.zero) return direction;

        float spreadX = Random.Range(-weaponHandler.FinalSpread.x, weaponHandler.FinalSpread.x);
        float spreadY = Random.Range(-weaponHandler.FinalSpread.y, weaponHandler.FinalSpread.y);
        Quaternion spreadRotation = Quaternion.Euler(spreadY, spreadX, 0);
        return spreadRotation * direction;
    }

}
