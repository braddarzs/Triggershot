using UnityEngine;

public class ExplosiveBullets : BulletHandler
{
    [SerializeField] float explosionRange;
    [SerializeField] GameObject explosionParticles;
    [SerializeField] LayerMask layerMask;
    public override void OnBulletCollision(GameObject objectCollided, Vector3 hitPoint,int damage)
    {

        Collider[] objectsHit = Physics.OverlapSphere(hitPoint,explosionRange,layerMask);

        foreach(Collider collider in objectsHit)
        {
            HealthComponent health = collider.gameObject.GetComponent<HealthComponent>();
            if (health)
            {
                Events.ParticleEvents.SpawnParticle?.Invoke(bloodParticles, objectCollided, hitPoint, true, 2f);
                Events.ParticleEvents.SpawnParticle?.Invoke(explosionParticles, objectCollided, hitPoint, false, 1f);

                Events.SoundEvents.PlaySound?.Invoke(hitBulletSound, objectCollided, hitPoint, true, 1f, 0.8f, 1f);
                health.ChangeHealth(-damage);
            }
        }

        Destroy(gameObject);
    }
}
