using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    [SerializeField] Room room;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;

        room.TriggerRoom();
    }
}
