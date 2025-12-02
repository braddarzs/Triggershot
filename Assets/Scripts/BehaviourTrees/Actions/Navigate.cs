using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Navigate To Player (Custom)",
    description: "Chases the player smoothly using NavMeshAgent with proper rotation updates and fallback movement.",
    story: "[Agent] moves toward [Player]",
    category: "Action/Navigation",
    id: "custom-nav-to-player-001")]
public class CustomNavigateToPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<float> Speed = new(3.5f);
    [SerializeReference] public BlackboardVariable<float> StoppingDistance = new(1f);
    [SerializeReference] public BlackboardVariable<string> SpeedParam = new("Speed");

    private NavMeshAgent agent;
    private Animator anim;

    protected override Status OnStart()
    {
        if (Agent.Value == null || Player.Value == null)
            return Status.Failure;

        agent = Agent.Value.GetComponentInChildren<NavMeshAgent>();
        anim = Agent.Value.GetComponentInChildren<Animator>();

        if (agent != null)
        {
            // NavMesh safety check
            if (!agent.isOnNavMesh)
            {
                Debug.LogWarning($"Agent '{Agent.Value.name}' is NOT on the NavMesh! Falling back to transform movement.");
                agent = null; // Force fallback movement
                return Status.Running;
            }

            agent.stoppingDistance = StoppingDistance.Value;
            agent.speed = Speed.Value;
            agent.updateRotation = true;
            agent.updatePosition = true;
        }

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Agent.Value == null || Player.Value == null)
            return Status.Failure;

        // NAVMESH MOVEMENT
        if (agent != null)
        {
            // Ensure agent is still valid (in case it fell off the NavMesh)
            if (!agent.isOnNavMesh)
            {
                Debug.LogWarning($"Agent '{Agent.Value.name}' left the NavMesh! Switching to transform movement.");
                agent = null;
                return Status.Running;
            }

            agent.SetDestination(Player.Value.transform.position);

            // Reached player?
            if (!agent.pathPending &&
                agent.remainingDistance <= agent.stoppingDistance + 0.05f)
            {
                UpdateAnimSpeed(0);
                return Status.Success;
            }

            UpdateAnimSpeed(agent.velocity.magnitude);
            return Status.Running;
        }

        // TRANSFORM-BASED MOVEMENT (fallback)
        Vector3 targetPos = Player.Value.transform.position;
        Vector3 dir = (targetPos - Agent.Value.transform.position).normalized;

        Agent.Value.transform.position += dir * Speed.Value * Time.deltaTime;

        // Rotate toward player
        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion lookRot = Quaternion.LookRotation(dir);
            Agent.Value.transform.rotation = Quaternion.RotateTowards(
                Agent.Value.transform.rotation,
                lookRot,
                360f * Time.deltaTime
            );
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        UpdateAnimSpeed(0);

        if (agent != null && agent.isOnNavMesh)
            agent.ResetPath();
    }

    private void UpdateAnimSpeed(float speed)
    {
        if (anim != null && !string.IsNullOrEmpty(SpeedParam.Value))
        {
            anim.SetFloat(SpeedParam.Value, speed);
        }
    }
}