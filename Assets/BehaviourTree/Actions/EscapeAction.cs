using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "EscapeAction",
    story: "[Agent] escapes from [Target]",
    category: "Action",
    id: "a971289c835ef57b09efb6539b856d9e")]
public partial class EscapeAction : Action
{
    [SerializeReference] public BlackboardVariable<NavMeshAgent> Agent;
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeReference] public BlackboardVariable<float> EscapeDistance;
    [SerializeReference] public BlackboardVariable<float> StoppingDistance;

    private Vector3 escapePoint;

    protected override Status OnStart()
    {
        Debug.Log("[EscapeAction] START");

        if (Agent.Value == null)
        {
            Debug.LogError("[EscapeAction] Agent is NULL");
            return Status.Failure;
        }

        if (Target.Value == null)
        {
            Debug.LogError("[EscapeAction] Target is NULL");
            return Status.Failure;
        }

        if (!Agent.Value.isOnNavMesh)
        {
            Debug.LogError("[EscapeAction] Agent is NOT on NavMesh");
            return Status.Failure;
        }

        Agent.Value.isStopped = false;

        Vector3 agentPos = Agent.Value.transform.position;
        Vector3 targetPos = Target.Value.position;

        Vector3 awayDir = (agentPos - targetPos).normalized;
        Debug.Log($"[EscapeAction] Away direction: {awayDir}");

        Vector3 desiredPoint = agentPos + awayDir * EscapeDistance.Value;
        Debug.Log($"[EscapeAction] Desired escape point: {desiredPoint}");

        if (NavMesh.SamplePosition(desiredPoint, out NavMeshHit hit, EscapeDistance.Value, NavMesh.AllAreas))
        {
            escapePoint = hit.position;

            Debug.Log($"[EscapeAction] NavMesh hit at: {escapePoint}");

            Agent.Value.stoppingDistance = StoppingDistance.Value;
            Agent.Value.SetDestination(escapePoint);

            Debug.Log($"[EscapeAction] Destination set. EscapeDistance={EscapeDistance.Value}, StoppingDistance={StoppingDistance.Value}");

            return Status.Running;
        }

        Debug.LogError("[EscapeAction] Failed to find valid NavMesh escape point");
        return Status.Failure;
    }

    protected override Status OnUpdate()
    {
        if (Agent.Value == null)
        {
            Debug.LogError("[EscapeAction] Agent became NULL during update");
            return Status.Failure;
        }

        if (Agent.Value.pathPending)
        {
            Debug.Log("[EscapeAction] Path pending...");
            return Status.Running;
        }

        //Debug.Log($"[EscapeAction] Remaining distance: {Agent.Value.remainingDistance}");

        if (Agent.Value.remainingDistance <= Agent.Value.stoppingDistance)
        {
            Debug.Log("[EscapeAction] Escape complete ?");
            return Status.Success;
        }

        return Status.Running;
    }
}
