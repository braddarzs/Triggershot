using DG.Tweening;
using MoreMountains.Tools;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

public class BloodParticleCollision : MonoBehaviour
{
    public GameObject decalPrefab;
    public BloodPool bloodPool;
    ParticleSystem ParticleSystem;
    List<ParticleCollisionEvent> collisionEvents;

    void Awake()
    {
        ParticleSystem = GetComponent<ParticleSystem>();
        collisionEvents = new List<ParticleCollisionEvent>();
    }

    void OnParticleCollision(GameObject other)
    {
        int eventCount = ParticlePhysicsExtensions.GetCollisionEvents(ParticleSystem, other, collisionEvents);

        for (int i = 0; i < eventCount; i++)
        {
            var collisionEvent = collisionEvents[i];

            Vector3 pos = collisionEvent.intersection;
            Vector3 normal = collisionEvent.normal;

            Transform parent = collisionEvent.colliderComponent != null
                ? collisionEvent.colliderComponent.transform
                : other.transform;

            SpawnDecal(pos, normal, parent);
        }
    }

    void SpawnDecal(Vector3 Position, Vector3 normal, Transform parentSurface)
    {
        Quaternion Rotation = Quaternion.LookRotation(-normal);

        GameObject decal = bloodPool.Get();
        decal.transform.position = Position + normal * 0.01f;
        decal.transform.rotation = Rotation;

        decal.transform.Rotate(Vector3.forward, Random.Range(0f, 360f), Space.Self);

        float scale = Random.Range(0.4f, 4f);
        float duration = Random.Range(5f, 10f);
        DecalProjector projector = decal.GetComponent<DecalProjector>();
        Vector3 endSize = new Vector3(scale, scale, 0.05f);

        DOTween.To(
            () => projector.size,
            x => projector.size = x,
            endSize,
            duration
        ).SetEase(Ease.OutQuad);
        StartCoroutine(ReleaseDelay(decal));
    }

    private IEnumerator ReleaseDelay(GameObject decal)
    {
        yield return new WaitForSeconds(15f);
        DecalProjector projector = decal.GetComponent<DecalProjector>();
        Vector3 endSize = new Vector3(0, 0, 0.05f);

        DOTween.To(
            () => projector.size,
            x => projector.size = x,
            endSize,
            5f
        ).SetEase(Ease.OutQuad);
        yield return new WaitForSeconds(5f);
        bloodPool.Release(decal);
    }

}
