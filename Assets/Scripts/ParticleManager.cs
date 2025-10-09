using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    private void OnEnable()
    {
        Events.ParticleEvents.SpawnParticle += SpawnParticles;
    }

    private void OnDisable()
    {
        Events.ParticleEvents.SpawnParticle -= SpawnParticles;
    }


    private void SpawnParticles(GameObject particlePrefab, GameObject parent, Vector3 pos, bool attach, float length)
    {
        print("spawning");
        GameObject particles = Instantiate(particlePrefab);
        if (attach) particles.transform.parent = parent.transform;

        particles.transform.position = pos;

        particles.GetComponent<ParticleSystem>().Play();

        Destroy(particles,length);
    }
}
