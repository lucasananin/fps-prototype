using FPS;
using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AiRotateTowardsTarget", story: "Agent rotates towards [Target]", category: "Action", id: "2d75109c9875a490f59110ee6258d086")]
public partial class AiRotateTowardsTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeReference] public BlackboardVariable<float> AngleThreshold = new(2f);
    [SerializeReference] public BlackboardVariable<bool> KeepRotating = new(false);
    [SerializeReference] public BlackboardVariable<bool> DisableAIPathRotation = new(false);

    private AiRotator _rotator = null;

    protected override Status OnStart()
    {
        if (_rotator == null)
            _rotator = GameObject.GetComponent<AiRotator>();

        if (KeepRotating) return Status.Running;

        _rotator.AngleThreshold = AngleThreshold;
        return _rotator.IsAligned(Target.Value.transform) ? Status.Success : Status.Running;
    }

    protected override Status OnUpdate()
    {
        var target = Target.Value.transform;
        _rotator.RotateTo(target);

        if (KeepRotating) return Status.Running;

        return _rotator.IsAligned(target) ? Status.Success : Status.Running;
    }

    //protected override void OnEnd()
    //{
    //}
}

