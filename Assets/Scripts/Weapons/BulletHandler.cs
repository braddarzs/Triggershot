using UnityEngine;

public class BulletHandler : MonoBehaviour
{
    public GameObject bloodParticles;
    public AudioClip missBulletSound;
    public AudioClip hitBulletSound;
    public virtual void OnBulletCollision(GameObject objectCollided, Vector3 hitPoint, int damage)
    {

    }
}
