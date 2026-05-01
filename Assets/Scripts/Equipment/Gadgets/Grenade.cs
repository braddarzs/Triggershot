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
                healthComponent.ChangeHealth(-damage);
            }
        }
        grenadeVisual.SetActive(false);
        ParticleManager.SpawnParticles(explosionParticles, null, transform.position, Quaternion.LookRotation(Vector3.zero), range, false, 4f);
        bounces--;
        if(bounces <= 0) Destroy(gameObject);
    }

}