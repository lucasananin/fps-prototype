using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AstarNavigateToTarget", story: "[Agent] navigates to [Target]", category: "Action", id: "cacccda1ee50aac08d5b4259f708b1c6")]
public partial class AstarNavigateToTargetAction : AstarNavBase
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Transform> Target;

    protected override Status OnStart()
    {
        base.OnStart();

        _nav.SetDestination(Target.Value.position);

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
