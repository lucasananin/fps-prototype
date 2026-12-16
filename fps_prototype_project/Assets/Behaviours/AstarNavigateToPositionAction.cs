using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AstarNavigateToPosition", story: "[Agent] navigates to [Position]", category: "Action", id: "d0e42a4ee59f02c9da4c78b8de671b47")]
public partial class AstarNavigateToPositionAction : AstarNavBase
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Vector3> Position;

    protected override Status OnStart()
    {
        base.OnStart();

        _nav.SetDestination(Position);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (_nav.HasReachedDestination())
        {
            return Status.Success;
        }

        return Status.Running;
    }
}
