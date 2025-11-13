using UnityEngine;

public static class ParticleManager
{
    public static void SpawnParticles(GameObject particlePrefab, GameObject parent, Vector3 pos, Quaternion rotation, bool attach, float length)
    {
        GameObject particles = Object.Instantiate(particlePrefab, pos, rotation);
        if (attach) particles.transform.parent = parent.transform;

        particles.GetComponent<ParticleSystem>().Play();

        Object.Destroy(particles, length);
    }
}