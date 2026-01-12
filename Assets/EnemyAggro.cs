using Unity.Behavior;
using UnityEngine;

public class EnemyAggro : MonoBehaviour
{
    [Header("Aggro Settings")]
    [SerializeField] float aggroRadius = 30f;
    [SerializeField] LayerMask enemyLayer;

    public void AggroAllEnemies()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, aggroRadius, enemyLayer);

        foreach (Collider hit in hits)
        {
            if(hit.gameObject.activeSelf)
            {
                hit.gameObject.GetComponent<BehaviorGraphAgent>().SetVariableValue("ChaseRange", 999f);
            }
        }
    }
}
