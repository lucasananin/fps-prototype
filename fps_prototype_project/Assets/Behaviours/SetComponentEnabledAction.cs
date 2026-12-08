using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Component Enabled", story: "Set [Component] enabled to [Value]", category: "Action", id: "dba0c87d475348690522b7d7b6308fdd")]
public partial class SetComponentEnabledAction : Action
{
    [SerializeReference] public BlackboardVariable<Behaviour> Component;
    [SerializeReference] public BlackboardVariable<bool> Value;

    protected override Status OnStart()
    {
        if (Component.Value == null)
            return Status.Failure;

        if (Component.Value.TryGetComponent(out Collider collider))
        {
            collider.enabled = Value.Value;
        }

        Component.Value.enabled = Value.Value;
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

