using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Collections;
using System.Collections.Generic;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "GunAttack", story: "Shoots the player", category: "Action", id: "9f5562e276b8ae4e4fadd1cf3bc2f4ce")]
public partial class GunAttackAction : Action
{
    [SerializeReference]
    public BlackboardVariable<Transform> playerTransform;
    [SerializeReference]
    public BlackboardVariable<Animator> animator;
    protected override Status OnStart()
    {

        EnemyGun enemyGun = GameObject.GetComponent<EnemyGun>();
        enemyGun.Shoot(playerTransform);
        animator.Value.SetTrigger("Shoot");
        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

