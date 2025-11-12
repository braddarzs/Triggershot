using UnityEngine;

public static class ParticleManager
{
    public static void SpawnParticles(GameObject particlePrefab, GameObject parent, Vector3 pos, bool attach, float length)
    {
        GameObject particles = Object.Instantiate(particlePrefab);
        if (attach) particles.transform.parent = parent.transform;

        particles.transform.position = pos;

        particles.GetComponent<ParticleSystem>().Play();

        Object.Destroy(particles, length);
    }
}