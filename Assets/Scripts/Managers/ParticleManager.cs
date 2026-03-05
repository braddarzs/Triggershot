using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.Android;
using static UnityEngine.Rendering.ProbeAdjustmentVolume;

public static class ParticleManager
{
    public static void SpawnParticles(GameObject particlePrefab, GameObject parent, Vector3 pos, Quaternion rotation, float scale, bool attach, float length)
    {
        GameObject particles = Object.Instantiate(particlePrefab, pos, rotation);
        if (attach) particles.transform.parent = parent.transform;
        ParticleSystem particleSystem = particles.GetComponent<ParticleSystem>();
        var shape = particleSystem.shape;
        var emission = particleSystem.emission;
        shape.radius = scale;
        particleSystem.Emit(Mathf.RoundToInt(30f * scale * scale));

        Object.Destroy(particles, length);
    }
}