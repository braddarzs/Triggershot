using UnityEngine;

public class EnemySpawnTrigger : MonoBehaviour
{
    [SerializeField] Room room;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;

        room.SpawnEnemies();
    }
}
