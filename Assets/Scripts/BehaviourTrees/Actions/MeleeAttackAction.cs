using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MeleeAttack", story: "Melees the player", category: "Action", id: "9f5562e276b8ae4e4fadd1cf3bc2f4cf")]
public partial class MeleeAttackAction : Action
{
    [SerializeReference]
    public BlackboardVariable<GameObject> attackArea;
    [SerializeReference]
    public BlackboardVariable<int> damage;
    [SerializeReference]
    public BlackboardVariable<string> tagToAttack;

    [SerializeReference]
    public BlackboardVariable<Animator> animator;

    [SerializeReference]
    public BlackboardVariable<GameObject> self;

    [SerializeReference]
    public BlackboardVariable<MMF_Player> attackFeedback;

    [HideInInspector]
    public Vector3 center;
    [HideInInspector]
    public float radius;

    private Status Attack()
    {
        center = attackArea.Value.transform.position;
        Collider[] hits = Physics.OverlapSphere(center, radius);

        animator.Value.SetTrigger("Attack");

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag(tagToAttack))
            {
                HealthComponent healthComponent = hit.transform.GetComponent<HealthComponent>();
                if (healthComponent != null)
                {
                    healthComponent.ChangeHealth(-damage,self.Value.transform.position);
                    attackFeedback.Value.PlayFeedbacks();
                }
                break;
            }
        }
        return Status.Success;
    }

    protected override Status OnStart()
    {
        radius = attackArea.Value.transform.lossyScale.x * 0.5f;
        Attack();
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

