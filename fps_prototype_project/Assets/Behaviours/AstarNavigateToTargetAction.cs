using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;
using lutilities.General;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AstarNavigateToTarget", story: "[Agent] navigates to [Target]", category: "Action", id: "cacccda1ee50aac08d5b4259f708b1c6")]
public partial class AstarNavigateToTargetAction : AstarNavBase
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeReference] public BlackboardVariable<bool> RepathOnTargetMoved = new(false);
    [SerializeReference] public BlackboardVariable<float> RepathDistance = new(3f);

    private Vector3 _destination = default;

    protected override Status OnStart()
    {
        base.OnStart();

        _destination = Target.Value.position;
        _nav.SetDestination(_destination);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (_nav.HasReachedDestination())
        {
            return Status.Success;
        }

        if (!TransformMethods.IsWithinDistance(Target.Value.position, _destination, RepathDistance))
        {
            _destination = Target.Value.position;
            _nav.SetDestination(_destination);
        }

        return Status.Running;
    }
}
