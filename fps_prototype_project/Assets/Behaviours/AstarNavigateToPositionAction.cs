using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Pathfinding;
using FPS;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AstarNavigateToPosition", story: "[Agent] navigates to [Position]", category: "Action", id: "d0e42a4ee59f02c9da4c78b8de671b47")]
public partial class AstarNavigateToPositionAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Vector3> Position;
    [SerializeReference] public BlackboardVariable<float> Speed = new(2f);
    [SerializeReference] public BlackboardVariable<float> EndReachedDistance = new(0.2f);
    [SerializeReference] public BlackboardVariable<float> SlowDownDistance = new(0.6f);

    private AIPath ai;
    private AiAnimator anim;

    protected override Status OnStart()
    {
        anim = anim != null ? anim : Agent.Value.GetComponent<AiAnimator>();
        ai = ai != null ? ai : Agent.Value.GetComponent<AIPath>();

        ai.isStopped = false;
        ai.maxSpeed = Speed;
        ai.slowdownDistance = SlowDownDistance;
        ai.endReachedDistance = EndReachedDistance;
        ai.destination = Position;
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

