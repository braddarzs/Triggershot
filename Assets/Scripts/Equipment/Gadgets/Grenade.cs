using UnityEngine;
using System.Collections;
using MoreMountains.Feedbacks;

public class Grenade : MonoBehaviour
{
    int damage;
    float range;
    float fuse;

    [SerializeField] GameObject grenadeVisual;
    [SerializeField] MMF_Player explosionFeedback;
    [SerializeField] LayerMask hitMask;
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

        Collider[] hits = Physics.OverlapSphere(transform.position, range,hitMask);

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out HealthComponent healthComponent))
            {
                healthComponent.ChangeHealth(-damage);
            }
        }
        grenadeVisual.SetActive(false);
        StartCoroutine(DestroyAfterFeedback());
    }

    private IEnumerator DestroyAfterFeedback()
    {
        yield return explosionFeedback.PlayFeedbacksCoroutine(transform.position,1f,false);

        Destroy(gameObject);
    }

}