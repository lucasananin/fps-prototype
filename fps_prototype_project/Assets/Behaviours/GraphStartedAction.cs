using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using FPS;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "GraphStarted", story: "Graph Started", category: "Action", id: "e9a72e010050c1d94fd64554a02cc913")]
public partial class GraphStartedAction : Action
{
    IGraphResettable[] _targets;

    protected override Status OnStart()
    {
        // Cached on first run so we don't allocate every restart
        _targets ??= GameObject.GetComponentsInChildren<IGraphResettable>(true);
        int _count = _targets.Length;

        for (int i = 0; i < _count; i++)
        {
            IGraphResettable target = _targets[i];
            target.OnGraphStarted();
        }

        return Status.Success;
    }

    //protected override Status OnUpdate()
    //{
    //    return Status.Success;
    //}

    //protected override void OnEnd()
    //{
    //}
}

