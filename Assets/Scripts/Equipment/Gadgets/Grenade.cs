using UnityEngine;
using System.Collections;

public class Grenade : MonoBehaviour
{
    int damage;
    float range;
    float fuse;

    public void Init(int damage, float range, float fuse)
    {
        this.damage = damage;
        this.range = range;
        this.fuse = fuse;

        StartCoroutine(FuseRoutine());
    }

    IEnumerator FuseRoutine()
    {
        yield return new WaitForSeconds(fuse);
        Explode();
    }

    void Explode()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, range);

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out HealthComponent healthComponent))
            {
                healthComponent.ChangeHealth(-damage);
            }
        }

        // TODO: VFX / SFX here

        Destroy(gameObject);
    }
}