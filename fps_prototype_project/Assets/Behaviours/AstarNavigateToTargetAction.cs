using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using FPS;
using Pathfinding;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AstarNavigateToTarget", story: "[Agent] navigates to [Target]", category: "Action", id: "cacccda1ee50aac08d5b4259f708b1c6")]
public partial class AstarNavigateToTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeReference] public BlackboardVariable<float> Speed = new(2f);
    [SerializeReference] public BlackboardVariable<float> EndReachedDistance = new(0.2f);
    [SerializeReference] public BlackboardVariable<float> SlowDownDistance = new(0.6f);

    private AIPath ai;
    private AiAnimator anim;

    protected override Status OnStart()
    {
        anim = anim != null ? anim : Agent.Value.GetComponent<AiAnimator>();
        ai = ai != null ? ai : Agent.Value.GetComponent<AIPath>();

        //ai.isStopped = false;
        ai.maxSpeed = Speed;
        ai.slowdownDistance = SlowDownDistance;
        ai.endReachedDistance = EndReachedDistance;
        ai.destination = Target.Value.position;
        ai.SearchPath();

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!ai.pathPending && (ai.reachedEndOfPath || !ai.hasPath))
        {
            return Status.Success;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        ai.destination = Agent.Value.transform.position;
        ai.SearchPath();
    }
}

