using System;
using FPS;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsOnLineOfSight", story: "Has Current_Target on line of sight", category: "Conditions", id: "b5fd0c607d582635881ad9fdc0a1da8a")]
public partial class HasTargetOnLineOfSightCondition : Condition
{
    private EnemyDetector _detector = null;

    public override bool IsTrue()
    {
        return _detector.IsCurrentTargetVisible();
    }

    public override void OnStart()
    {
        if (_detector == null)
            _detector = GameObject.GetComponent<EnemyDetector>();
    }

    //public override void OnEnd()
    //{
    //}
}
