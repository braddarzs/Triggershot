using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "GetPlayer", story: "Gets player transform", category: "Action", id: "cb46d199ccf6e05020b12bd74eb90154")]
public partial class GetPlayerAction : Action
{
    [SerializeReference]
    public BlackboardVariable<Transform> PlayerTransform;

    protected override Status OnStart()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogWarning("GetPlayerAction: No GameObject with tag 'Player' found!");
            return Status.Failure;
        }
        Debug.Log(PlayerTransform);
        PlayerTransform.Value = player.transform;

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

