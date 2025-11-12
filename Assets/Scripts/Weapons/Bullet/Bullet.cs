using UnityEngine;

public class Bullet : MonoBehaviour
{

    private void Start()
    {
        Invoke(nameof(Deactivate), .3f);
    }

    private void Deactivate()
    {
        Destroy(gameObject);
    }

}
