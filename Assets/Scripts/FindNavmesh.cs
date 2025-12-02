using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class SurfaceFinder : MonoBehaviour
{
    [ContextMenu("Find All NavMesh Surfaces")]
    void FindSurfaces()
    {
        var surfaces = FindObjectsOfType<NavMeshSurface>(true);

        foreach (var surface in surfaces)
        {
            Debug.Log("Found NavMeshSurface on: " + surface.gameObject.name, surface.gameObject);
        }
    }
}