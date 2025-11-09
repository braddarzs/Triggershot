using UnityEngine;

public class Briefcase : MonoBehaviour
{
    private bool collected;
    private void OnTriggerEnter(Collider other)
    {
        
        if(other.transform.CompareTag("Player") && !collected)
        {
            collected = true;

            Events.UpgradeEvents.TriggerUpgrade?.Invoke("Random");

            Destroy(gameObject);
        }
    }
}
