using UnityEngine;
using System.Collections.Generic;
public class PiercingBullet : BulletHandler
{
    [SerializeField] int maximumTargets;
    private List<GameObject> objectsHit;

    private void Start()
    {
        objectsHit = new List<GameObject>();
    }
    public override void OnBulletCollision(GameObject objectCollided, Vector3 hitPoint,int damage)
    {

        if (!(maximumTargets > objectsHit.Count) || objectsHit.Contains(objectCollided))
        {
            return;
        }

        objectsHit.Add(objectCollided);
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
            Destroy(gameObject);
        }

        if (maximumTargets <= objectsHit.Count) Destroy(gameObject);

    }
}
