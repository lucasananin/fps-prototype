using FPS;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DetectEnemy", story: "Update [Enemy_Detector] and assign a [Target]", category: "Action", id: "91dbba772c05d5e0b6d70585ab0abcdc")]
public partial class DetectEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyDetector> Enemy_Detector;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Enemy_Detector.Value.UpdateDetector();
        //return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

