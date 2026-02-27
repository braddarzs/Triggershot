using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    [SerializeField] Room room;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;

        other.GetComponent<PlayerController>().isPassive = false;
        other.GetComponent<EquipmentHandler>().currentGun.state = GunHandler.GunState.Idle;
        room.TriggerRoom();
    }
}
