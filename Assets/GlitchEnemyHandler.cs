using System.Collections.Generic;
using UnityEngine;

public class GlitchEnemyHandler : MonoBehaviour
{

    private List<Vector3> glitchLocations = new List<Vector3>();
    [SerializeField] GameObject glitchPrefab;

    private void OnEnable()
    {
        Events.GameEvents.ExitEnabled += SpawnGlitches;
        Events.EnemyEvents.EnemyDeath += AddGlitchLocation;
    }
    private void OnDisable()
    {
        Events.GameEvents.ExitEnabled -= SpawnGlitches;
        Events.EnemyEvents.EnemyDeath -= AddGlitchLocation;
    }


    private void AddGlitchLocation(Vector3 position)
    {
        print("adding glitch");
        glitchLocations.Add(position);
    }

    private void SpawnGlitches(int time)
    {
        foreach (Vector3 glitchLocation in glitchLocations)
        {
            print("spawning glitch");

            Ray ray = new Ray(glitchLocation + Vector3.up * 5f, Vector3.down);

            if (Physics.Raycast(ray, out RaycastHit hit, 20f))
            {
                Quaternion surfaceRotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

                Quaternion randomZ = Quaternion.Euler(-90f, 0f, Random.Range(0f, 360f));

                Vector3 spawnPos = hit.point + hit.normal * 0.1f;
                Quaternion finalRotation = surfaceRotation * randomZ;

                Instantiate(glitchPrefab, spawnPos, finalRotation);
            }
        }
    }
}
