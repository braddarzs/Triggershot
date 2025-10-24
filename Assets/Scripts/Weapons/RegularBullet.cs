using UnityEngine;

public class RegularBullet : BulletHandler
{
  
    public override void OnBulletCollision(GameObject objectCollided, Vector3 hitPoint,int damage)
    {
        HealthComponent health = objectCollided.GetComponent<HealthComponent>();

        if (health)
        {
            Events.ParticleEvents.SpawnParticle?.Invoke(bloodParticles, objectCollided, hitPoint, true, 2f);
            Events.SoundEvents.PlaySound?.Invoke(hitBulletSound, objectCollided, hitPoint, true, 1f, 0.8f, 1f);
            health.ChangeHealth(-damage);
        }
        else
        {
            Events.SoundEvents.PlaySound?.Invoke(missBulletSound, objectCollided, hitPoint, true, 1f, 0.8f, 1f);
        }

        Destroy(gameObject);
    }
}
