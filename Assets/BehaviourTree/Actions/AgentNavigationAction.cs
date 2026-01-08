using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AgentNavigationAction", story: "[Agent] sets target to [Target]", category: "Action", id: "3685b552294e6aca0c9db269a25c540e")]
public partial class AgentNavigationAction : Action
{
    [SerializeReference] public BlackboardVariable<NavMeshAgent> agent;
    [SerializeReference] public BlackboardVariable<Transform> target;
    [SerializeReference] public BlackboardVariable<Animator> animator;
    [SerializeReference] public BlackboardVariable<string> animatorSpeedVariable;
    [SerializeReference] public BlackboardVariable<float> StoppingDistance;

    protected override Status OnStart()
    {
       if (agent.Value == null || target.Value == null)
            return Status.Failure;

        if (!agent.Value.isOnNavMesh)
            return Status.Failure;

        agent.Value.stoppingDistance = StoppingDistance.Value;

        agent.Value.SetDestination(target.Value.position);




        float speed = agent.Value.velocity.magnitude;
        animator.Value.SetFloat(animatorSpeedVariable.Value, speed);

        return Status.Success;
    }
}

