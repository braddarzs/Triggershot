using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Grenade : MonoBehaviour
{
    int damage;
    float range;
    float fuse;
    int bounces;

    [SerializeField] GameObject grenadeVisual;
    [SerializeField] GameObject explosionParticles;
    [SerializeField] LayerMask hitMask;
    [SerializeField] SO_WeaponEventsChannel weaponEventsChannel;
    [SerializeField] MMF_Player damageNumbersFeedback;
    [SerializeField] MMF_Player explosionFeedback;
    public void Init(int damage, float range, float fuse,int bounces)
    {
        this.damage = damage;
        this.range = range;
        this.fuse = fuse;
        this.bounces = bounces;
        
        //StartCoroutine(FuseRoutine());
    }

    IEnumerator FuseRoutine()
    {
        yield return new WaitForSeconds(fuse);
        Explode();
    }

    private void OnCollisionEnter(Collision collision)
    {
        Explode();
    }

    void Explode()
    {

        Collider[] hits = Physics.OverlapSphere(transform.position, range,hitMask);

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out HealthComponent healthComponent))
            {
                weaponEventsChannel?.OnBulletHit?.Invoke(false);
                damageNumbersFeedback?.PlayFeedbacks(hit.transform.position, damage);
                healthComponent.ChangeHealth(-damage);
            }
        }
        grenadeVisual.SetActive(false);
        ParticleManager.SpawnParticles(explosionParticles, null, transform.position, Quaternion.LookRotation(Vector3.zero), range, false, 4f);
        explosionFeedback.PlayFeedbacks();
        bounces--;
        if(bounces <= 0) Destroy(gameObject);
    }

}