using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DashAttack", story: "[Agent] dashes at [Player]", category: "Action", id: "809c95e262314d7234f9d2a58eb2edc3")]
public partial class DashAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<NavMeshAgent> Agent;
    [SerializeReference] public BlackboardVariable<Transform> Player;
    [SerializeReference] public BlackboardVariable<bool> attacking;

    [SerializeReference] public BlackboardVariable<Animator> animator;
    [SerializeReference] public BlackboardVariable<string> animatorStunnedTriggerVariable;
    [SerializeReference] public BlackboardVariable<string> animatorAttackTriggerVariable;

    [SerializeReference] public BlackboardVariable<float> dashSpeed;
    [SerializeReference] public BlackboardVariable<float> dashDuration;
    [SerializeReference] public BlackboardVariable<Vector3> dashDirection;

    [SerializeReference] public BlackboardVariable<float> hitRadius;
    [SerializeReference] public BlackboardVariable<int> damage;

    private float _timer;
    private bool _hasHitPlayer;

    protected override Status OnStart()
    {
        if (Agent.Value == null || Player.Value == null)
            return Status.Failure;

        _timer = 0f;
        _hasHitPlayer = false;

        Agent.Value.isStopped = true;
        Agent.Value.updateRotation = false;

        animator.Value.SetTrigger(animatorAttackTriggerVariable.Value);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        _timer += Time.deltaTime;

        Agent.Value.transform.position += dashDirection.Value * dashSpeed * Time.deltaTime;

        if (!_hasHitPlayer)
        {
            Collider[] hits = Physics.OverlapSphere(
                Agent.Value.transform.position,
                hitRadius.Value
            );

            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    hit.GetComponent<HealthComponent>()?.ChangeHealth(-damage.Value);

                    _hasHitPlayer = true;
                    break;
                }
            }
        }

        if (_timer >= dashDuration.Value || animator.Value.GetBool("Dead"))
        {
            return Status.Success;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (Agent.Value != null)
        {
            animator.Value.SetTrigger(animatorStunnedTriggerVariable.Value);
            attacking.Value = false;
            Agent.Value.isStopped = false;
            Agent.Value.updateRotation = true;
        }
    }
}
