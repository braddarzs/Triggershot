using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "StopPathfindingAction", story: "[Agent] stops pathfinding", category: "Action", id: "3c3c98805cc82547272074002b0d0ef0")]
public partial class StopPathfindingAction : Action
{
    [SerializeReference] public BlackboardVariable<NavMeshAgent> Agent;

    protected override Status OnStart()
    {
        if (Agent.Value == null)
            return Status.Failure;

        if (Agent.Value.isOnNavMesh)
        {
            Agent.Value.ResetPath();
            Agent.Value.isStopped = true;
        }

        return Status.Success;
    }
}

