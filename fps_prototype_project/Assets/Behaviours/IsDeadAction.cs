using lutilities.Damage;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "IsDead", story: "[Agent_Health] is dead", category: "Action/Conditional", id: "6a64e7cc8d12e1b3dd9fe9b1cfa35ffa")]
public partial class IsDeadAction : Action
{
    [SerializeReference] public BlackboardVariable<AbstractHealth> Agent_Health;

    protected override Status OnStart()
    {
        return Agent_Health.Value.IsDead ? Status.Success : Status.Failure;
        //return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

