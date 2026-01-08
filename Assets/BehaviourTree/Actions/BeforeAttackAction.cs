using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using MoreMountains.Feedbacks;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BeforeAttackAction", story: "Agent primes attack", category: "Action", id: "ec93156922538fd573e42de4d388e7a0")]
public partial class BeforeAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<MMF_Player> BeforeAttackFeedback;
    [SerializeReference] public BlackboardVariable<NavMeshAgent> Agent;
    [SerializeReference] public BlackboardVariable<Transform> Player;
    [SerializeReference] public BlackboardVariable<Vector3> DirectionToAttack;
    protected override Status OnStart()
    {

        BeforeAttackFeedback.Value.PlayFeedbacks();

        DirectionToAttack.Value = (Player.Value.position - Agent.Value.transform.position).normalized;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

