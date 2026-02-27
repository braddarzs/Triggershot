using UnityEngine;

public class EnemySpawnTrigger : MonoBehaviour
{
    [SerializeField] Room room;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;

        other.GetComponent<PlayerController>().isPassive = true;
        other.GetComponent<EquipmentHandler>().currentGun.state = GunHandler.GunState.Holstered;
        room.SpawnEnemies();
    }
}
