using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using FPS;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetAstarRotationEnabled", story: "Set astar rotation to [Value]", category: "Action", id: "4408c50bbff5c521bb7125646c0e9f62")]
public partial class SetAstarRotationEnabledAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> Value;

    private AiNavigator _nav = null;

    protected override Status OnStart()
    {
        if (_nav == null)
            _nav = GameObject.GetComponent<AiNavigator>();

        _nav.EnableRotation(Value.Value);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

