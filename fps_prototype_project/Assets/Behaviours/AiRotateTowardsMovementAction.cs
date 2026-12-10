using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using FPS;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AiRotateTowardsMovement", story: "Rotate Self towards movement", category: "Action", id: "0c9bd491a1f777bbcb8bbb0df36ec3ab")]
public partial class AiRotateTowardsMovementAction : Action
{
    private AiRotator _rotator = null;

    protected override Status OnStart()
    {
        if (_rotator == null)
        {
            _rotator = GameObject.GetComponent<AiRotator>();
        }

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        _rotator.RotateToMovement();
        return Status.Running;
    }

    //protected override void OnEnd()
    //{
    //}
}

