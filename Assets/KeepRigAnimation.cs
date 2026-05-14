using UnityEngine;

public class KeepRigAnimation : MonoBehaviour
{
    [SerializeField] float destructionTime;
    [SerializeField] float yTransform;
    public void UnparentRig()
    {
        transform.parent = null;
        transform.position = new Vector3(transform.position.x, transform.position.y + yTransform, transform.position.z);
        Destroy(gameObject,destructionTime);
    }
}
