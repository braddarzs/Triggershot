using MoreMountains.Feedbacks;
using System.Collections;
using UnityEngine;

public class EndSafe : MonoBehaviour
{
    public bool canTrigger = false;
    [SerializeField] GameObject gameOverPrefab;
    [SerializeField] GameObject briefcase;
    [SerializeField] MMF_Player safeFeedback;
    [SerializeField] Room room;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (canTrigger)
            {
                briefcase.SetActive(false);
                safeFeedback.PlayFeedbacks();
                canTrigger = false;
                room.FinalRoom();
                GetComponent<IntelUnlock>().UnlockIntel();
            }
        }
    }

}

    


