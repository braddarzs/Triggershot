using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using MoreMountains.Feedbacks;
using System.Collections;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DashAttack", story: "[Agent] dashes at [Player]", category: "Action", id: "809c95e262314d7234f9d2a58eb2edc3")]
public partial class DashAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<NavMeshAgent> Agent;
    [SerializeReference] public BlackboardVariable<Transform> Player;

    [SerializeReference] public BlackboardVariable<bool> attacking;

    [SerializeReference] public BlackboardVariable<Animator> animator;
    [SerializeReference] public BlackboardVariable<string> animatorStunnedTriggerVariable;

    [SerializeReference] public BlackboardVariable<float> dashSpeed;
    [SerializeReference] public BlackboardVariable<float> dashDuration;
    [SerializeReference] public BlackboardVariable<Vector3> dashDirection;

    private float _timer;


    protected override Status OnStart()
    {
        if (Agent.Value == null || Player.Value == null)
            return Status.Failure;

        _timer = 0f;


        Agent.Value.isStopped = true;
        Agent.Value.updateRotation = false;


        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        _timer += Time.deltaTime;

        Agent.Value.transform.position += dashDirection.Value * dashSpeed * Time.deltaTime;

        if (_timer >= dashDuration)
        {

            return Status.Success;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (Agent.Value != null)
        {
            animator.Value.SetTrigger(animatorStunnedTriggerVariable);
            attacking.Value = false;
            Agent.Value.isStopped = false;
            Agent.Value.updateRotation = true;
        }
    }

}


