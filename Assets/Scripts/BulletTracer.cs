using UnityEngine;

public class BulletTracer : MonoBehaviour
{
    private TrailRenderer line;
    private Vector3 startPosition;

    void Awake()
    {
        startPosition = transform.position;
    }
}
