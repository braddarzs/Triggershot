using UnityEngine;

public class Intel : MonoBehaviour
{
    private bool collected = false;
    public int intelAmount;
    [SerializeField] AudioClip CollectSound;

    private void Start()
    {
        Destroy(gameObject, 30f);
    }

    private void OnTriggerEnter(Collider other)
    {
        print(other.transform.tag);
        if(other.transform.CompareTag("Player") && !collected)
        {
            collected = true;

            Events.PlayerEvents.IncrementIntel?.Invoke(intelAmount);

            AudioSource.PlayClipAtPoint(CollectSound, transform.position);

            Destroy(gameObject);
        }
    }
}
